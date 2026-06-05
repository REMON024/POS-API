using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetCashDrawerSession;

public sealed record GetCashDrawerSessionQuery(Guid SessionId) : IRequest<Result<CashDrawerSessionDto>>;
