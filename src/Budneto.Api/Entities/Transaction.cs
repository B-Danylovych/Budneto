using Budneto.Api.Entities.Enums;

namespace Budneto.Api.Entities;

public class Transaction
{
    public int Id { get; set; }
    public int SourceAccountId { get; set; }
    public FlowType FlowType { get; set; }
    public string? Description { get; set; }
    public string? Note { get; set; }
    public DateTime OccurredAt { get; set; }
    public Account? SourceAccount { get; set; }
    public ICollection<CategoryTransactionItem> CategoryTransactionItems { get; set; }
        = new List<CategoryTransactionItem>();
    public ICollection<AccountTransferItem> AccountTransferItems { get; set; }
        = new List<AccountTransferItem>();
}