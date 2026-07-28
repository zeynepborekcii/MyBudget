using MyBudget.Domain.Common;
using MyBudget.Domain.Enums;
using System.Text.Json;

namespace MyBudget.Domain.Entities;

/// <summary>
/// Kullanıcıya verilecek uyarı ve içgörüleri tutar.
/// V1'de Local, V2'de Firebase Push, V3'te ise AI tarafından üretilen 
/// akıllı tasarruf önerilerini tutacak şekilde esnek tasarlanmıştır.
/// </summary>
public class Notification : BaseAuditableEntity
{
    public Guid UserId { get; set; }
    
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    
    public bool IsRead { get; set; }
    
    // Mobil uygulamanın bildirime tıklayınca ilgili ekrana gidebilmesi için
    public string? ActionUrl { get; set; }
    
    // V2/V3 (Push/AI) geçişleri için JSON formatında esnek ekstra veri.
    // PostgreSQL jsonb kolonu ile tam uyumlu çalışması için System.Text.Json.JsonDocument kullanılmıştır.
    public JsonDocument? PayloadMetadata { get; set; }

    public User User { get; set; } = null!;
}
