namespace Budneto.Api.Entities;

public class Category
{
    public int Id { get; set; }
    public int BudgetId { get; set; }
    public CategoryType Type { get; set; }
    public decimal Amount { get; set; }
    public Budget Budget { get; set; }
}