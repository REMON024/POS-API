using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetTrialBalance;

public sealed record GetTrialBalanceQuery(Guid PeriodId) : IRequest<Result<TrialBalanceDto>>;
