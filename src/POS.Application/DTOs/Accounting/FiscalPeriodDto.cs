using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record FiscalPeriodDto(
    Guid              Id,
    int               Year,
    int               Month,
    string            Name,
    DateTime          StartDate,
    DateTime          EndDate,
    FiscalPeriodStatus Status,
    DateTime?         ClosedAt);
