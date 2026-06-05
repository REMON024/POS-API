using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetFiscalPeriods;

public sealed record GetFiscalPeriodsQuery : IRequest<Result<IReadOnlyList<FiscalPeriodDto>>>;
