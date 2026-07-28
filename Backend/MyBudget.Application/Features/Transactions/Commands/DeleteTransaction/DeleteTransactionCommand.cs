using MediatR;
using System.Text.Json.Serialization;

namespace MyBudget.Application.Features.Transactions.Commands.DeleteTransaction;

public class DeleteTransactionCommand : IRequest<Unit>
{
    [JsonIgnore]
    public Guid UserId { get; set; }

    public Guid Id { get; set; }
}
