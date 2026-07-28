using MediatR;
using MyBudget.Application.Features.Transactions.DTOs;
using System.Text.Json.Serialization;

namespace MyBudget.Application.Features.Transactions.Queries.GetTransactionById;

public class GetTransactionByIdQuery : IRequest<TransactionDto>
{
    [JsonIgnore]
    public Guid UserId { get; set; }

    public Guid Id { get; set; }
}
