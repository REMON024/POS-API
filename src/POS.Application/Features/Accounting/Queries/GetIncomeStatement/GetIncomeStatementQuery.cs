using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetIncomeStatement;

public sealed record GetIncomeStatementQuery(Guid PeriodId) : IRequest<Result<IncomeStatementDto>>;
