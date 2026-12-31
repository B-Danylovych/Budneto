namespace Budneto.Api.Entities;

public class BudgetItem
{
    public int Id { get; set; }
    public required int BudgetId { get; set; }
    public required int CategoryId { get; set; }
    public decimal PlannedAmount { get; set; } 
    // app's responsibility to make sure planned amount doesn't exceed total budget amount
    public Budget? Budget { get; set; }
    public Category? Category { get; set; }
}