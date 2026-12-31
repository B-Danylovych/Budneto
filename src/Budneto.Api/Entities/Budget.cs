namespace Budneto.Api.Entities;

public class Budget
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required DateOnly PeriodStart { get; set { field = new DateOnly(field.Year, field.Month, 1); } }

    //when reducing amounts, app's responsibility to make sure budget items amount sum doesn't exceed totals
    public decimal TotalPlannedIncome { get; set; }
    public decimal TotalPlannedExpense { get; set; }
    public ICollection<BudgetItem> BudgetItems { get; set; } = new List<BudgetItem>();
    public ICollection<CategoryTransactionItem> CategoryTransactionItems { get; set; }
        = new List<CategoryTransactionItem>();
}