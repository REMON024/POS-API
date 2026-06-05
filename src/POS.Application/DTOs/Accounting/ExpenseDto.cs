using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record ExpenseDto(
    Guid            Id,
    Guid            FiscalPeriodId,
    string          FiscalPeriodName,
    ExpenseCategory Category,
    string          Description,
    decimal         Amount,
    string?         ReceiptUrl,
    string          CreatedBy,
    Guid?           JournalEntryId,
    DateTime        PaidAt,
    DateTime        CreatedAt);
