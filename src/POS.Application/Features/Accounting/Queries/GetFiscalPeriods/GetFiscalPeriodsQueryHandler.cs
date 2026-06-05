using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;

namespace POS.Application.Features.Accounting.Queries.GetFiscalPeriods;

public sealed class GetFiscalPeriodsQueryHandler(AppDbContext db)
    : IRequestHandler<GetFiscalPeriodsQuery, Result<IReadOnlyList<FiscalPeriodDto>>>
{
    public async Task<Result<IReadOnlyList<FiscalPeriodDto>>> Handle(
        GetFiscalPeriodsQuery request,
        CancellationToken cancellationToken)
    {
        var periods = await db.FiscalPeriods
            .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month)
            .Select(p => new FiscalPeriodDto(
                p.Id, p.Year, p.Month, p.Name, p.StartDate, p.EndDate, p.Status, p.ClosedAt))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<FiscalPeriodDto>>.Success(periods.AsReadOnly());
    }
}
