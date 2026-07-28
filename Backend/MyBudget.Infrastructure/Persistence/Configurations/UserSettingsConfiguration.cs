using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBudget.Domain.Entities;

namespace MyBudget.Infrastructure.Persistence.Configurations;

public class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
{
    public void Configure(EntityTypeBuilder<UserSettings> builder)
    {
        builder.ToTable("UserSettings");
        builder.HasKey(s => s.Id);

        // Enum'ları string olarak kaydetmek daha okunabilirdir ve enum sıralaması değiştiğinde veriyi bozmaz.
        builder.Property(s => s.BaseCurrency)
            .HasConversion<string>()
            .HasMaxLength(3);

        builder.Property(s => s.Theme)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(s => s.Language).HasMaxLength(10);
    }
}
