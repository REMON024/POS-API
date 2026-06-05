using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.CreateChartOfAccount;

public sealed record CreateChartOfAccountCommand(
    string         AccountCode,
    string         AccountName,
    AccountType    AccountType,
    AccountSubType AccountSubType,
    Guid?          ParentId,
    string?        Description) : IRequest<Result<ChartOfAccountDto>>;
