using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBudget.Domain.Entities;

namespace MyBudget.Infrastructure.Persistence.Configurations;

public class ScheduledTransactionConfiguration : IEntityTypeConfiguration<ScheduledTransaction>
{
    public void Configure(EntityTypeBuilder<ScheduledTransaction> builder)
    {
        builder.ToTable("ScheduledTransactions");
        builder.HasKey(t => t.Id);

        builder.ComplexProperty(t => t.Amount, amountBuilder =>
        {
            amountBuilder.Property(m => m.Amount)
                .HasColumnName("Amount")
                .HasPrecision(18, 4)
                .IsRequired();
                
            amountBuilder.Property(m => m.Currency)
                .HasColumnName("Currency")
                .HasConversion<string>()
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.ScheduleType).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.CustomCronExpression).HasMaxLength(100);

        // Hızlı arama / scheduler için index eklendi
        builder.HasIndex(t => t.NextExecutionDate);
        
        // Kullanıcının gelecekteki harcamalarını listelemek için Composite Index eklendi.
        builder.HasIndex(t => new { t.UserId, t.NextExecutionDate });

        builder.HasOne(t => t.Category)
            .WithMany(c => c.ScheduledTransactions)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.User)
            .WithMany(u => u.ScheduledTransactions)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
