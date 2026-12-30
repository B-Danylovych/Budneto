namespace Budneto.Api.Entities;

public class Budget
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required DateOnly PeriodStart { get; set { field = new DateOnly(field.Year, field.Month, 1); } }
    public ICollection<BudgetItem> Items { get; set; } = new List<BudgetItem>();
    public ICollection<CategoryTransactionItem> CategoryTransactionItems { get; set; }
        = new List<CategoryTransactionItem>();
}