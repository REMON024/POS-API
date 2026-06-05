using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.CloseCashDrawer;

public sealed class CloseCashDrawerCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseCashDrawerCommand, Result<CashDrawerSessionDto>>
{
    public async Task<Result<CashDrawerSessionDto>> Handle(
        CloseCashDrawerCommand request,
        CancellationToken cancellationToken)
    {
        var session = await db.CashDrawerSessions
            .Include(s => s.Transactions)
            .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken);

        if (session is null)
            return Result<CashDrawerSessionDto>.Failure("Cash drawer session not found.");

        if (session.Status != CashDrawerStatus.Open)
            return Result<CashDrawerSessionDto>.Failure("Session is already closed.");

        var cashIn  = session.Transactions.Where(t =>
            t.Type is CashDrawerTxType.OpeningFloat or
                      CashDrawerTxType.SalesCash or
                      CashDrawerTxType.CashIn)
            .Sum(t => t.Amount);

        var cashOut = session.Transactions.Where(t =>
            t.Type is CashDrawerTxType.RefundCash or
                      CashDrawerTxType.CashOut or
                      CashDrawerTxType.PettyCash or
                      CashDrawerTxType.BankDeposit)
            .Sum(t => t.Amount);

        session.ExpectedClosingBalance = cashIn - cashOut;
        session.ActualClosingBalance   = request.ActualClosingBalance;
        session.Variance               = request.ActualClosingBalance - session.ExpectedClosingBalance;
        session.Status                 = CashDrawerStatus.Closed;
        session.Notes                  = request.Notes;
        session.ClosedAt               = DateTime.UtcNow;

        await unitOfWork.CommitAsync(cancellationToken);

        return Result<CashDrawerSessionDto>.Success(new CashDrawerSessionDto(
            session.Id, session.CounterId, session.CashierId, session.OpeningBalance,
            session.ExpectedClosingBalance, session.ActualClosingBalance, session.Variance,
            session.Status, session.Notes, session.OpenedAt, session.ClosedAt,
            session.Transactions.Select(t => new CashDrawerTransactionDto(
                t.Id, t.Type, t.Amount, t.Description, t.OrderId, t.CreatedAt))
             .ToList().AsReadOnly()));
    }
}
