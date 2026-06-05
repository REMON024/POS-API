using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Infrastructure.Persistence;

namespace POS.Application.Features.Accounting.Queries.GetCashDrawerSession;

public sealed class GetCashDrawerSessionQueryHandler(AppDbContext db)
    : IRequestHandler<GetCashDrawerSessionQuery, Result<CashDrawerSessionDto>>
{
    public async Task<Result<CashDrawerSessionDto>> Handle(
        GetCashDrawerSessionQuery request,
        CancellationToken cancellationToken)
    {
        var session = await db.CashDrawerSessions
            .Include(s => s.Transactions)
            .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken);

        if (session is null)
            return Result<CashDrawerSessionDto>.Failure("Cash drawer session not found.");

        return Result<CashDrawerSessionDto>.Success(new CashDrawerSessionDto(
            session.Id, session.CounterId, session.CashierId,
            session.OpeningBalance, session.ExpectedClosingBalance,
            session.ActualClosingBalance, session.Variance,
            session.Status, session.Notes, session.OpenedAt, session.ClosedAt,
            session.Transactions
                .OrderBy(t => t.CreatedAt)
                .Select(t => new CashDrawerTransactionDto(
                    t.Id, t.Type, t.Amount, t.Description, t.OrderId, t.CreatedAt))
                .ToList().AsReadOnly()));
    }
}
