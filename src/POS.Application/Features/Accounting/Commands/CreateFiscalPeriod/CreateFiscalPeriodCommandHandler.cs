using MediatR;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;

namespace POS.Application.Features.Accounting.Commands.CreateFiscalPeriod;

public sealed class CreateFiscalPeriodCommandHandler(
    AppDbContext db,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateFiscalPeriodCommand, Result<FiscalPeriodDto>>
{
    public async Task<Result<FiscalPeriodDto>> Handle(
        CreateFiscalPeriodCommand request,
        CancellationToken cancellationToken)
    {
        var exists = await db.FiscalPeriods
            .AnyAsync(p => p.Year == request.Year && p.Month == request.Month, cancellationToken);

        if (exists)
            return Result<FiscalPeriodDto>.Failure(
                $"Fiscal period {request.Year}-{request.Month:D2} already exists.");

        var start = new DateTime(request.Year, request.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end   = start.AddMonths(1).AddTicks(-1);
        var name  = start.ToString("MMMM yyyy");

        var period = new FiscalPeriod
        {
            Year      = request.Year,
            Month     = request.Month,
            Name      = name,
            StartDate = start,
            EndDate   = end
        };

        await db.FiscalPeriods.AddAsync(period, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<FiscalPeriodDto>.Success(ToDto(period));
    }

    private static FiscalPeriodDto ToDto(FiscalPeriod p) => new(
        p.Id, p.Year, p.Month, p.Name, p.StartDate, p.EndDate, p.Status, p.ClosedAt);
}
