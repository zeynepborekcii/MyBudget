using MyBudget.Domain.Common;
using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Entities;

/// <summary>
/// Harcamaların ve gelirlerin gruplanmasını sağlar.
/// Uygulamanın temel amacı finansal farkındalık olduğundan, Analytics modülü 
/// pasta grafikleri, trend analizleri ve en çok harcanan kategorileri bu entity üzerinden üretir.
/// Soft-delete haricinde, geçici olarak gizlenmesi için IsArchived özelliği barındırır.
/// </summary>
public class Category : BaseAuditableEntity
{
    // Sistem kategorileri (varsayılanlar) için null olabilir.
    public Guid? UserId { get; set; }
    
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public string IconCode { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
    public bool IsDefault { get; set; }
    public bool IsArchived { get; set; }

    public User? User { get; set; }
    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();
    public ICollection<ScheduledTransaction> ScheduledTransactions { get; private set; } = new List<ScheduledTransaction>();
}
