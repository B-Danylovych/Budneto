namespace Budneto.Api.Entities;

public class AccountTransferItem
{
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
    public Account? Account { get; set; }
    public Transaction? Transaction { get; set; }
}