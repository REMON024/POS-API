using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Queries.GetDailySalesSummary;

public sealed class GetDailySalesSummaryQueryHandler(AppDbContext db)
    : IRequestHandler<GetDailySalesSummaryQuery, Result<DailySalesSummaryDto>>
{
    public async Task<Result<DailySalesSummaryDto>> Handle(
        GetDailySalesSummaryQuery request,
        CancellationToken cancellationToken)
    {
        var dayStart = DateTime.SpecifyKind(request.Date.Date, DateTimeKind.Utc);
        var dayEnd   = dayStart.AddDays(1);

        var orders = await db.Orders
            .Include(o => o.Payments)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.CreatedAt >= dayStart && o.CreatedAt < dayEnd &&
                        o.Status == OrderStatus.Completed)
            .ToListAsync(cancellationToken);

        var returns = await db.OrderReturns
            .Include(r => r.Items)
            .Where(r => r.CreatedAt >= dayStart && r.CreatedAt < dayEnd &&
                        r.Status == ReturnStatus.Completed)
            .ToListAsync(cancellationToken);

        var grossSales    = orders.Sum(o => o.Total);
        var totalDiscounts = orders.Sum(o => o.DiscountTotal);
        var totalReturns  = returns.Sum(r => r.Items.Sum(i => i.RefundAmount));
        var totalTax      = orders.Sum(o => o.TaxTotal);
        var netSales      = grossSales - totalReturns;
        var netRevenue    = netSales - totalTax;
        var totalCOGS     = orders.Sum(o =>
            o.Items.Sum(i => i.Quantity * (i.Product.CostPrice ?? 0m)));
        var grossProfit   = netRevenue - totalCOGS;

        var paymentBreakdown = orders
            .SelectMany(o => o.Payments.Where(p => p.Status == PaymentStatus.Success))
            .GroupBy(p => p.Method)
            .Select(g => new PaymentBreakdownDto(g.Key, g.Count(), g.Sum(p => p.Amount)))
            .ToList();

        var hourlySales = orders
            .GroupBy(o => o.CreatedAt.Hour)
            .Select(g => new HourlySalesDto(g.Key, g.Count(), g.Sum(o => o.Total)))
            .OrderBy(h => h.Hour)
            .ToList();

        return Result<DailySalesSummaryDto>.Success(new DailySalesSummaryDto(
            request.Date.Date,
            orders.Count,
            grossSales,
            totalDiscounts,
            totalReturns,
            netSales,
            totalTax,
            netRevenue,
            totalCOGS,
            grossProfit,
            paymentBreakdown.AsReadOnly(),
            hourlySales.AsReadOnly()));
    }
}
