using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.OpenCashDrawer;

public sealed class OpenCashDrawerCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<OpenCashDrawerCommand, Result<CashDrawerSessionDto>>
{
    public async Task<Result<CashDrawerSessionDto>> Handle(
        OpenCashDrawerCommand request,
        CancellationToken cancellationToken)
    {
        var alreadyOpen = await db.CashDrawerSessions
            .AnyAsync(s => s.CounterId == request.CounterId &&
                           s.Status == CashDrawerStatus.Open, cancellationToken);

        if (alreadyOpen)
            return Result<CashDrawerSessionDto>.Failure(
                "A cash drawer session is already open for this counter.");

        var session = new CashDrawerSession
        {
            CounterId      = request.CounterId,
            CashierId      = request.CashierId,
            OpeningBalance = request.OpeningBalance,
            ExpectedClosingBalance = request.OpeningBalance,
            Transactions = [new CashDrawerTransaction
            {
                Type        = CashDrawerTxType.OpeningFloat,
                Amount      = request.OpeningBalance,
                Description = "Opening float"
            }]
        };

        await db.CashDrawerSessions.AddAsync(session, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<CashDrawerSessionDto>.Success(ToDto(session));
    }

    private static CashDrawerSessionDto ToDto(CashDrawerSession s) => new(
        s.Id, s.CounterId, s.CashierId, s.OpeningBalance, s.ExpectedClosingBalance,
        s.ActualClosingBalance, s.Variance, s.Status, s.Notes, s.OpenedAt, s.ClosedAt,
        s.Transactions.Select(t => new CashDrawerTransactionDto(
            t.Id, t.Type, t.Amount, t.Description, t.OrderId, t.CreatedAt))
         .ToList().AsReadOnly());
}
