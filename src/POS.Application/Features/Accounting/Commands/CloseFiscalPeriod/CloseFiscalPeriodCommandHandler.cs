using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.CloseFiscalPeriod;

public sealed class CloseFiscalPeriodCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseFiscalPeriodCommand, Result<FiscalPeriodDto>>
{
    public async Task<Result<FiscalPeriodDto>> Handle(
        CloseFiscalPeriodCommand request,
        CancellationToken cancellationToken)
    {
        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId, cancellationToken);

        if (period is null)
            return Result<FiscalPeriodDto>.Failure("Fiscal period not found.");

        if (period.Status != FiscalPeriodStatus.Open)
            return Result<FiscalPeriodDto>.Failure($"Period is already {period.Status}.");

        var hasDraftEntries = await db.JournalEntries
            .AnyAsync(e => e.FiscalPeriodId == period.Id &&
                           e.Status == JournalEntryStatus.Draft, cancellationToken);

        if (hasDraftEntries)
            return Result<FiscalPeriodDto>.Failure(
                "Cannot close period with unposted draft journal entries.");

        period.Status   = FiscalPeriodStatus.Closed;
        period.ClosedAt = DateTime.UtcNow;
        period.ClosedBy = request.ClosedBy;

        await unitOfWork.CommitAsync(cancellationToken);

        return Result<FiscalPeriodDto>.Success(new FiscalPeriodDto(
            period.Id, period.Year, period.Month, period.Name,
            period.StartDate, period.EndDate, period.Status, period.ClosedAt));
    }
}
