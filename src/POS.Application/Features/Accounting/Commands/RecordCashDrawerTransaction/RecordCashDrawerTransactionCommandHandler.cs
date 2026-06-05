using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.RecordCashDrawerTransaction;

public sealed class RecordCashDrawerTransactionCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordCashDrawerTransactionCommand, Result<CashDrawerTransactionDto>>
{
    public async Task<Result<CashDrawerTransactionDto>> Handle(
        RecordCashDrawerTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var session = await db.CashDrawerSessions
            .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken);

        if (session is null)
            return Result<CashDrawerTransactionDto>.Failure("Cash drawer session not found.");

        if (session.Status != CashDrawerStatus.Open)
            return Result<CashDrawerTransactionDto>.Failure("Session is closed.");

        var tx = new CashDrawerTransaction
        {
            SessionId   = request.SessionId,
            Type        = request.Type,
            Amount      = request.Amount,
            Description = request.Description,
            OrderId     = request.OrderId
        };

        await db.CashDrawerTransactions.AddAsync(tx, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<CashDrawerTransactionDto>.Success(new CashDrawerTransactionDto(
            tx.Id, tx.Type, tx.Amount, tx.Description, tx.OrderId, tx.CreatedAt));
    }
}
