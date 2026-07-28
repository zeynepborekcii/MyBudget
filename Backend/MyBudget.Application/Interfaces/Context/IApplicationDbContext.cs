using Microsoft.EntityFrameworkCore;
using MyBudget.Domain.Entities;

namespace MyBudget.Application.Interfaces.Context;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<UserSettings> UserSettings { get; }
    DbSet<UserSession> UserSessions { get; }
    DbSet<Category> Categories { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<ScheduledTransaction> ScheduledTransactions { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
