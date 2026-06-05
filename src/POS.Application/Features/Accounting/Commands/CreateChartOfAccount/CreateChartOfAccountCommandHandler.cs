using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;

namespace POS.Application.Features.Accounting.Commands.CreateChartOfAccount;

public sealed class CreateChartOfAccountCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateChartOfAccountCommand, Result<ChartOfAccountDto>>
{
    public async Task<Result<ChartOfAccountDto>> Handle(
        CreateChartOfAccountCommand request,
        CancellationToken cancellationToken)
    {
        var exists = await db.ChartOfAccounts
            .AnyAsync(a => a.AccountCode == request.AccountCode, cancellationToken);

        if (exists)
            return Result<ChartOfAccountDto>.Failure($"Account code '{request.AccountCode}' already exists.");

        if (request.ParentId.HasValue)
        {
            var parentExists = await db.ChartOfAccounts
                .AnyAsync(a => a.Id == request.ParentId, cancellationToken);

            if (!parentExists)
                return Result<ChartOfAccountDto>.Failure("Parent account not found.");
        }

        var account = new ChartOfAccount
        {
            AccountCode    = request.AccountCode,
            AccountName    = request.AccountName,
            AccountType    = request.AccountType,
            AccountSubType = request.AccountSubType,
            ParentId       = request.ParentId,
            Description    = request.Description
        };

        await db.ChartOfAccounts.AddAsync(account, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<ChartOfAccountDto>.Success(ToDto(account));
    }

    private static ChartOfAccountDto ToDto(ChartOfAccount a) => new(
        a.Id, a.AccountCode, a.AccountName, a.AccountType, a.AccountSubType,
        a.ParentId, a.Description, a.IsActive, a.IsSystemAccount);
}
