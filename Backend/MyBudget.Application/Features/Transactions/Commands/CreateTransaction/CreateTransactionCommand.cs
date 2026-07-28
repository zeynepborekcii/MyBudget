using MediatR;
using MyBudget.Domain.Enums;
using System.Text.Json.Serialization;

namespace MyBudget.Application.Features.Transactions.Commands.CreateTransaction;

public class CreateTransactionCommand : IRequest<Guid>
{
    [JsonIgnore]
    public Guid UserId { get; set; }

    public Guid CategoryId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? ReceiptImageId { get; set; }
    public string? Note { get; set; }
}
