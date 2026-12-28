namespace Budneto.Api.Entities;

public class Category
{
    public int Id { get; set; }
    public required CategoryType Type { get; set; }
    public required string Name { get; set; }
    public ICollection<BudgetItem> Items { get; set; } = new List<BudgetItem>();
}