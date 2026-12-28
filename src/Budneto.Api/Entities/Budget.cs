namespace Budneto.Api.Entities;

public class Budget
{
    public int Id { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public ICollection<Category> Categories { get; set; } = new List<Category>();
}
