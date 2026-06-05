using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetTaxReport;

public sealed record GetTaxReportQuery(Guid PeriodId) : IRequest<Result<TaxReportDto>>;
