using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Commands.CreateFiscalPeriod;

public sealed record CreateFiscalPeriodCommand(int Year, int Month) : IRequest<Result<FiscalPeriodDto>>;
