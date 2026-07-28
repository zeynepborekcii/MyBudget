using MyBudget.Domain.Common;
using MyBudget.Domain.Enums;
using MyBudget.Domain.ValueObjects;

namespace MyBudget.Domain.Entities;

public class Transaction : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
    
    public Money Amount { get; set; } = null!;
    public TransactionType Type { get; set; }
    public DateTime TransactionDate { get; set; }
    
    // Storage agnostik (AWS S3, MinIO vb.) olması için dosya yolu değil, ID veya ObjectKey tutulur.
    public string? ReceiptImageId { get; set; }
    public string? Note { get; set; }

    public User User { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
