namespace Budneto.Api.Entities;

public class Account
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public bool IsArchived { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<AccountTransferItem> AccountTransferItems { get; set; } = new List<AccountTransferItem>();
}