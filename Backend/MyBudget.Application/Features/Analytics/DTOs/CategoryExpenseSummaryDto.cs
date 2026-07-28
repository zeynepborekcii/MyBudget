namespace MyBudget.Application.Features.Analytics.DTOs;

public class CategoryExpenseSummaryDto
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ColorHex { get; set; } = string.Empty;
    public string IconCode { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal Percentage { get; set; }
}
