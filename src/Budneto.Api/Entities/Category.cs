using Budneto.Api.Entities.Enums;

namespace Budneto.Api.Entities;

public class Category
{
    public int Id { get; set; }
    public required FlowType FlowType { get; set; }
    public required string Name { get; set; }
    public SystemCategoryType? SystemCategoryType { get; set; }
    public ICollection<BudgetItem> BudgetItems { get; set; } = new List<BudgetItem>();
    public ICollection<CategoryTransactionItem> CategoryTransactionItems { get; set; }
        = new List<CategoryTransactionItem>();
}