using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Accounting;

namespace POS.Application.Features.Accounting.Queries.GetDailySalesSummary;

public sealed record GetDailySalesSummaryQuery(DateTime Date) : IRequest<Result<DailySalesSummaryDto>>;
