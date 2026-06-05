using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;

namespace POS.Application.Features.Accounting.Queries.GetTaxReport;

public sealed class GetTaxReportQueryHandler(AppDbContext db)
    : IRequestHandler<GetTaxReportQuery, Result<TaxReportDto>>
{
    public async Task<Result<TaxReportDto>> Handle(
        GetTaxReportQuery request,
        CancellationToken cancellationToken)
    {
        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId, cancellationToken);

        if (period is null)
            return Result<TaxReportDto>.Failure("Fiscal period not found.");

        var lines = await db.TaxEntries
            .Where(t => t.FiscalPeriodId == request.PeriodId)
            .GroupBy(t => new { t.TaxType, t.Rate })
            .Select(g => new TaxReportLineDto(
                g.Key.TaxType,
                g.Key.Rate,
                g.Sum(t => t.TaxableAmount),
                g.Sum(t => t.TaxAmount),
                g.Count()))
            .OrderBy(l => l.TaxType).ThenBy(l => l.Rate)
            .ToListAsync(cancellationToken);

        return Result<TaxReportDto>.Success(new TaxReportDto(
            period.Year, period.Month, period.Name,
            lines.AsReadOnly(),
            lines.Sum(l => l.TaxableAmount),
            lines.Sum(l => l.TaxAmount)));
    }
}
