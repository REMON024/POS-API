using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.RecordCashDrawerTransaction;

public sealed record RecordCashDrawerTransactionCommand(
    Guid             SessionId,
    CashDrawerTxType Type,
    decimal          Amount,
    string?          Description,
    Guid?            OrderId) : IRequest<Result<CashDrawerTransactionDto>>;
