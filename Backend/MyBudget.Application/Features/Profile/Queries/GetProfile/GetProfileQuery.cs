using MediatR;
using MyBudget.Application.Features.Profile.DTOs;

namespace MyBudget.Application.Features.Profile.Queries.GetProfile;

public class GetProfileQuery : IRequest<ProfileDto>
{
    public Guid UserId { get; set; }
}
