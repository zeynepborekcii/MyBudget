using MediatR;
using MyBudget.Application.Common.Pagination;
using MyBudget.Application.Features.Transactions.DTOs;
using MyBudget.Domain.Enums;
using System.Text.Json.Serialization;

namespace MyBudget.Application.Features.Transactions.Queries.GetTransactions;

public class GetTransactionsQuery : PaginationParameters, IRequest<PagedResult<TransactionDto>>
{
    [JsonIgnore]
    public Guid UserId { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? CategoryId { get; set; }
    public TransactionType? Type { get; set; }
    public string? Search { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public DatePreset? DatePreset { get; set; }
    public TransactionSortBy? SortBy { get; set; }
    public SortDirection? SortDirection { get; set; }
}
