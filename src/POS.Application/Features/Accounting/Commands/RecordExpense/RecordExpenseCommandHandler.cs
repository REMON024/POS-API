using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Shared.Enums;

namespace POS.Application.Features.Accounting.Commands.RecordExpense;

public sealed class RecordExpenseCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordExpenseCommand, Result<ExpenseDto>>
{
    public async Task<Result<ExpenseDto>> Handle(
        RecordExpenseCommand request,
        CancellationToken cancellationToken)
    {
        var period = await db.FiscalPeriods
            .FirstOrDefaultAsync(p => p.Id == request.FiscalPeriodId, cancellationToken);

        if (period is null)
            return Result<ExpenseDto>.Failure("Fiscal period not found.");

        if (period.Status != FiscalPeriodStatus.Open)
            return Result<ExpenseDto>.Failure("Cannot record expense in a closed period.");

        var expense = new Expense
        {
            FiscalPeriodId = request.FiscalPeriodId,
            Category       = request.Category,
            Description    = request.Description,
            Amount         = request.Amount,
            ReceiptUrl     = request.ReceiptUrl,
            CreatedBy      = request.CreatedBy,
            PaidAt         = request.PaidAt
        };

        await db.Expenses.AddAsync(expense, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<ExpenseDto>.Success(new ExpenseDto(
            expense.Id, expense.FiscalPeriodId, period.Name, expense.Category,
            expense.Description, expense.Amount, expense.ReceiptUrl,
            expense.CreatedBy, expense.JournalEntryId, expense.PaidAt, expense.CreatedAt));
    }
}
