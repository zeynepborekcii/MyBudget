namespace MyBudget.Application.Features.Profile.DTOs;

public class ProfileDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ProfileImageId { get; set; }
    public DateTime CreatedAt { get; set; }
}
