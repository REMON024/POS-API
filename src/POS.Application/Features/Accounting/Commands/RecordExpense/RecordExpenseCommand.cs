using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.RecordExpense;

public sealed record RecordExpenseCommand(
    Guid            FiscalPeriodId,
    ExpenseCategory Category,
    string          Description,
    decimal         Amount,
    string?         ReceiptUrl,
    string          CreatedBy,
    DateTime        PaidAt) : IRequest<Result<ExpenseDto>>;
