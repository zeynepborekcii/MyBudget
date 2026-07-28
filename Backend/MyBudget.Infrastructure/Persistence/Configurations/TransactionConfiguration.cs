using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBudget.Domain.Entities;

namespace MyBudget.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(t => t.Id);
        builder.HasQueryFilter(t => !t.IsDeleted);

        // Value Object (Money) konfigürasyonu - C# 12 / EF 8 Complex Type mantığıyla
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

        builder.Property(t => t.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(t => t.ReceiptImageId).HasMaxLength(500);
        builder.Property(t => t.Note).HasMaxLength(1000);

        builder.HasIndex(t => t.TransactionDate);
        
        // Analytics modülü ağırlıklı olarak "kullanıcının şu tarih aralığındaki harcamaları" sorgusunu atacaktır.
        // Bu yüzden UserId ve TransactionDate için Composite Index eklenmiştir.
        builder.HasIndex(t => new { t.UserId, t.TransactionDate });

        // Bir kategori silinirse ona bağlı işlemler (Transaction) de silinmesin diye Restrict kullanıldı.
        builder.HasOne(t => t.Category)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.User)
            .WithMany(u => u.Transactions)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
