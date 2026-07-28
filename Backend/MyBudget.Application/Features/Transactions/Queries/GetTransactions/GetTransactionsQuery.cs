using MediatR;
using MyBudget.Application.Features.Transactions.DTOs;
using MyBudget.Domain.Enums;
using System.Text.Json.Serialization;

namespace MyBudget.Application.Features.Transactions.Queries.GetTransactions;

public class GetTransactionsQuery : IRequest<List<TransactionDto>>
{
    [JsonIgnore]
    public Guid UserId { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? CategoryId { get; set; }
    public TransactionType? Type { get; set; }
}
