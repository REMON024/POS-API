using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.PostSaleJournalEntry;

public sealed class PostSaleJournalEntryCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<PostSaleJournalEntryCommand, Result<JournalEntryDto>>
{
    public async Task<Result<JournalEntryDto>> Handle(
        PostSaleJournalEntryCommand request,
        CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .Include(o => o.Payments)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return Result<JournalEntryDto>.Failure("Order not found.");

        var alreadyPosted = await db.JournalEntries
            .AnyAsync(e => e.Reference == "SALE" &&
                           e.ReferenceId == order.Id &&
                           e.Status == JournalEntryStatus.Posted, cancellationToken);

        if (alreadyPosted)
            return Result<JournalEntryDto>.Failure("Sale journal entry already posted for this order.");

        var period = await GetOrCreatePeriodAsync(order.CreatedAt, cancellationToken);

        var accounts = await db.ChartOfAccounts
            .Where(a => a.IsSystemAccount && a.IsActive)
            .ToListAsync(cancellationToken);

        var cashAccount     = accounts.First(a => a.AccountSubType == AccountSubType.Cash);
        var revenueAccount  = accounts.First(a => a.AccountSubType == AccountSubType.SalesRevenue);
        var taxPayable      = accounts.First(a => a.AccountSubType == AccountSubType.TaxPayable);
        var cogsAccount     = accounts.First(a => a.AccountSubType == AccountSubType.CostOfGoodsSold);
        var inventoryAccount = accounts.First(a => a.AccountSubType == AccountSubType.Inventory);

        var entryCount  = await db.JournalEntries.CountAsync(e => e.FiscalPeriodId == period.Id, cancellationToken);
        var entryNumber = $"JE-{period.Year}{period.Month:D2}-{(entryCount + 1):D4}";

        var lines = new List<JournalEntryLine>();
        var lineOrder = 1;

        // Dr. Cash (for cash payments)
        var cashPayments = order.Payments
            .Where(p => p.Method == PaymentMethod.Cash && p.Status == PaymentStatus.Success)
            .Sum(p => p.Amount);

        if (cashPayments > 0)
            lines.Add(new JournalEntryLine
            {
                AccountId   = cashAccount.Id,
                Description = $"Cash collected - Order {order.OrderNumber}",
                Debit       = cashPayments,
                LineOrder   = lineOrder++
            });

        // Dr. Cash for non-cash (simplified as cash-equivalent for now)
        var cardPayments = order.Payments
            .Where(p => p.Method != PaymentMethod.Cash && p.Status == PaymentStatus.Success)
            .Sum(p => p.Amount);

        if (cardPayments > 0)
            lines.Add(new JournalEntryLine
            {
                AccountId   = cashAccount.Id,
                Description = $"Card/digital payment - Order {order.OrderNumber}",
                Debit       = cardPayments,
                LineOrder   = lineOrder++
            });

        // Cr. Sales Revenue (net of tax)
        var netRevenue = order.Total - order.TaxTotal;
        if (netRevenue > 0)
            lines.Add(new JournalEntryLine
            {
                AccountId   = revenueAccount.Id,
                Description = $"Sales revenue - Order {order.OrderNumber}",
                Credit      = netRevenue,
                LineOrder   = lineOrder++
            });

        // Cr. Tax Payable
        if (order.TaxTotal > 0)
            lines.Add(new JournalEntryLine
            {
                AccountId   = taxPayable.Id,
                Description = $"Tax collected - Order {order.OrderNumber}",
                Credit      = order.TaxTotal,
                LineOrder   = lineOrder++
            });

        // Dr. COGS / Cr. Inventory
        var cogs = order.Items.Sum(i => i.Quantity * (i.Product.CostPrice ?? 0m));
        if (cogs > 0)
        {
            lines.Add(new JournalEntryLine
            {
                AccountId   = cogsAccount.Id,
                Description = $"COGS - Order {order.OrderNumber}",
                Debit       = cogs,
                LineOrder   = lineOrder++
            });
            lines.Add(new JournalEntryLine
            {
                AccountId   = inventoryAccount.Id,
                Description = $"Inventory reduction - Order {order.OrderNumber}",
                Credit      = cogs,
                LineOrder   = lineOrder
            });
        }

        var entry = new JournalEntry
        {
            EntryNumber    = entryNumber,
            FiscalPeriodId = period.Id,
            Description    = $"Sale - Order {order.OrderNumber}",
            Reference      = "SALE",
            ReferenceId    = order.Id,
            CreatedBy      = request.PostedBy,
            Status         = JournalEntryStatus.Posted,
            PostedAt       = DateTime.UtcNow,
            Lines          = lines
        };

        await db.JournalEntries.AddAsync(entry, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        var allAccounts = accounts.ToDictionary(a => a.Id);
        return Result<JournalEntryDto>.Success(new JournalEntryDto(
            entry.Id, entry.EntryNumber, entry.FiscalPeriodId, period.Name,
            entry.Description, entry.Reference, entry.ReferenceId, entry.Status,
            entry.CreatedBy, entry.PostedAt, entry.CreatedAt,
            lines.Sum(l => l.Debit), lines.Sum(l => l.Credit),
            lines.Select(l => new JournalEntryLineDto(
                l.Id, l.AccountId,
                allAccounts.TryGetValue(l.AccountId, out var acc) ? acc.AccountCode : "",
                allAccounts.TryGetValue(l.AccountId, out acc) ? acc.AccountName : "",
                l.Description, l.Debit, l.Credit, l.LineOrder))
             .OrderBy(l => l.LineOrder).ToList().AsReadOnly()));
    }

    private async Task<Domain.Entities.FiscalPeriod> GetOrCreatePeriodAsync(
        DateTime date, CancellationToken ct)
    {
        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Year == date.Year && p.Month == date.Month, ct);

        if (period is not null) return period;

        var start = new DateTime(date.Year, date.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        period = new Domain.Entities.FiscalPeriod
        {
            Year      = date.Year,
            Month     = date.Month,
            Name      = start.ToString("MMMM yyyy"),
            StartDate = start,
            EndDate   = start.AddMonths(1).AddTicks(-1)
        };
        await db.FiscalPeriods.AddAsync(period, ct);
        await unitOfWork.CommitAsync(ct);
        return period;
    }
}
