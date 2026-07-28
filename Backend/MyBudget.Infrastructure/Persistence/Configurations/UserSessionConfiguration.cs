using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBudget.Domain.Entities;

namespace MyBudget.Infrastructure.Persistence.Configurations;

public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.ToTable("UserSessions");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.RefreshToken).IsRequired().HasMaxLength(250);
        builder.HasIndex(s => s.RefreshToken).IsUnique();

        builder.Property(s => s.DeviceName).HasMaxLength(200);
        builder.Property(s => s.IpAddress).HasMaxLength(50);
    }
}
