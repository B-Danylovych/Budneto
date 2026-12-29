namespace Budneto.Api.Entities;

public class Budget
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required DateOnly BudgetMonth { get; set { field = new DateOnly(field.Year, field.Month, 1); } }
    public decimal PlannedTotalIncome { get; set; }
    public decimal PlannedTotalExpense { get; set; }
    public ICollection<BudgetItem> Items { get; set; } = new List<BudgetItem>();
}