using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.OpenCashDrawer;

public sealed record OpenCashDrawerCommand(
    Guid    CounterId,
    string  CashierId,
    decimal OpeningBalance) : IRequest<Result<CashDrawerSessionDto>>;
