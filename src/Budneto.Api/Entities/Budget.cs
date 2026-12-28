namespace Budneto.Api.Entities;

public class Budget
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public ICollection<BudgetItem> Items { get; set; } = new List<BudgetItem>();
}