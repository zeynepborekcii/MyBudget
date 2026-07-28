using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;

namespace MyBudget.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(c => c.Id);
        builder.HasQueryFilter(c => !c.IsDeleted);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.IconCode).HasMaxLength(50);
        builder.Property(c => c.ColorHex).HasMaxLength(10);

        builder.Property(c => c.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne(c => c.User)
            .WithMany(u => u.Categories)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        SeedData(builder);
    }

    private void SeedData(EntityTypeBuilder<Category> builder)
    {
        // ÖNEMLİ: HasData içerisinde DateTime.UtcNow kullanılırsa EF Core her migration komutunda zamanın değiştiğini algılar
        // ve gereksiz UpdateData migration'ları üretir. Bu yüzden zaman sabitlenmiştir (UTC).
        var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            // Gelir Kategorileri
            CreateCategory("10000000-0000-0000-0000-000000000001", "Maaş", TransactionType.Income, "salary", "#4CAF50", 1, fixedDate),
            CreateCategory("10000000-0000-0000-0000-000000000002", "Burs", TransactionType.Income, "scholarship", "#8BC34A", 2, fixedDate),
            CreateCategory("10000000-0000-0000-0000-000000000003", "Ek Gelir", TransactionType.Income, "extra", "#CDDC39", 3, fixedDate),
            CreateCategory("10000000-0000-0000-0000-000000000004", "Hediye", TransactionType.Income, "gift", "#FFEB3B", 4, fixedDate),
            CreateCategory("10000000-0000-0000-0000-000000000005", "Faiz", TransactionType.Income, "interest", "#FFC107", 5, fixedDate),
            CreateCategory("10000000-0000-0000-0000-000000000006", "Diğer", TransactionType.Income, "other_income", "#9E9E9E", 6, fixedDate),

            // Gider Kategorileri
            CreateCategory("20000000-0000-0000-0000-000000000001", "Market", TransactionType.Expense, "grocery", "#F44336", 1, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000002", "Ulaşım", TransactionType.Expense, "transport", "#E91E63", 2, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000003", "Yemek", TransactionType.Expense, "restaurant", "#9C27B0", 3, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000004", "Kahve", TransactionType.Expense, "coffee", "#795548", 4, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000005", "Fatura", TransactionType.Expense, "receipt", "#673AB7", 5, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000006", "Kira", TransactionType.Expense, "home", "#3F51B5", 6, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000007", "Sağlık", TransactionType.Expense, "health", "#2196F3", 7, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000008", "Eğitim", TransactionType.Expense, "education", "#03A9F4", 8, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000009", "Giyim", TransactionType.Expense, "clothing", "#00BCD4", 9, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000010", "Eğlence", TransactionType.Expense, "entertainment", "#009688", 10, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000011", "Teknoloji", TransactionType.Expense, "technology", "#607D8B", 11, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000012", "Abonelik", TransactionType.Expense, "subscription", "#FF9800", 12, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000013", "Ev", TransactionType.Expense, "house", "#FF5722", 13, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000014", "Seyahat", TransactionType.Expense, "flight", "#3E2723", 14, fixedDate),
            CreateCategory("20000000-0000-0000-0000-000000000015", "Diğer", TransactionType.Expense, "other_expense", "#9E9E9E", 15, fixedDate)
        );
    }

    private static Category CreateCategory(string id, string name, TransactionType type, string icon, string color, int order, DateTime createdAt)
    {
        return new Category
        {
            Id = Guid.Parse(id),
            UserId = null,
            Name = name,
            Type = type,
            IconCode = icon,
            ColorHex = color,
            DisplayOrder = order,
            IsDefault = true,
            IsArchived = false,
            IsDeleted = false,
            CreatedAt = createdAt
        };
    }
}
