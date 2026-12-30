namespace Budneto.Api.Entities;

public class CategoryTransactionItem
{
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public int CategoryId { get; set; }
    public int? BudgetId { get; set; }
    public decimal Amount { get; set; }
    public Category? Category { get; set; }
    public Transaction? Transaction { get; set; }
    public Budget? Budget { get; set; }
}