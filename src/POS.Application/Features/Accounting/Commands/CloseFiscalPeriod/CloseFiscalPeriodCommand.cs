using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.CloseFiscalPeriod;

public sealed record CloseFiscalPeriodCommand(Guid PeriodId, string ClosedBy) : IRequest<Result<FiscalPeriodDto>>;
