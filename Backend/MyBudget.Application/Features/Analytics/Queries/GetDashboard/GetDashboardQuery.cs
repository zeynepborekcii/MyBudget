using MediatR;
using MyBudget.Application.Features.Analytics.DTOs;

namespace MyBudget.Application.Features.Analytics.Queries.GetDashboard;

public class GetDashboardQuery : IRequest<DashboardDto>
{
    public Guid UserId { get; set; }
}
