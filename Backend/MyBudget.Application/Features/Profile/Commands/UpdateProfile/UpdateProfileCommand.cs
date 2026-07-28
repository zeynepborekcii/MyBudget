using MediatR;

namespace MyBudget.Application.Features.Profile.Commands.UpdateProfile;

public class UpdateProfileCommand : IRequest<Unit>
{
    [System.Text.Json.Serialization.JsonIgnore]
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfileImageId { get; set; }
}
