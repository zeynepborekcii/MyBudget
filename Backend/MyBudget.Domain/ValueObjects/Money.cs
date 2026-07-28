using MyBudget.Domain.Enums;

namespace MyBudget.Domain.ValueObjects;

/// <summary>
/// Para birimi ve tutarı kapsülleyen yalın Value Object.
/// AI ve Analytics modülleri, sadece tutar üzerinden değil, her zaman kur bilgisiyle (Currency)
/// analiz yapmak için bu nesneyi baz alacaktır. Yalnızca veri taşır, hesaplama veya kur çevirisi yapmaz.
/// </summary>
public record Money(decimal Amount, Currency Currency);
