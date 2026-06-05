using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.CloseCashDrawer;

public sealed record CloseCashDrawerCommand(
    Guid    SessionId,
    decimal ActualClosingBalance,
    string? Notes) : IRequest<Result<CashDrawerSessionDto>>;
