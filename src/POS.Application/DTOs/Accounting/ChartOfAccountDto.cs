using POS.Shared.Enums;

namespace POS.Application.DTOs.Accounting;

public record ChartOfAccountDto(
    Guid           Id,
    string         AccountCode,
    string         AccountName,
    AccountType    AccountType,
    AccountSubType AccountSubType,
    Guid?          ParentId,
    string?        Description,
    bool           IsActive,
    bool           IsSystemAccount);
