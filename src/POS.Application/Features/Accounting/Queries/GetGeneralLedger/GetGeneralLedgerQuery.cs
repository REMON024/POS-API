using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetGeneralLedger;

public sealed record GetGeneralLedgerQuery(
    Guid     AccountId,
    Guid     PeriodId) : IRequest<Result<GeneralLedgerDto>>;
