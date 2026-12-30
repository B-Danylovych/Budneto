using Budneto.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Budneto.Api.Data.Configurstions;

public class AccountTransferItemConfiguration : IEntityTypeConfiguration<AccountTransferItem>
{
    public void Configure(EntityTypeBuilder<AccountTransferItem> builder)
    {
        builder.ToTable("account_transfer_items");

        builder.HasKey(ati => ati.Id);
        builder.Property(ati => ati.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        builder.HasOne(ati => ati.Transaction)
            .WithMany(tr => tr.AccountTransferItems)
            .HasForeignKey(ati => ati.TransactionId)
            .HasConstraintName("account_transfer_items_transaction_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        builder.Property(ati => ati.TransactionId)
            .HasColumnName("transaction_id");

        builder.HasOne(ati => ati.Account)
            .WithMany(a => a.AccountTransferItems)
            .HasForeignKey(ati => ati.AccountId)
            .HasConstraintName("account_transfer_items_account_id_fkey")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(cti => cti.AccountId)
            .HasColumnName("account_id");

        builder.Property(cti => cti.Amount)
            .HasColumnName("amount")
            .HasPrecision(19, 4)
            .IsRequired();
    }
}
//public int Id { get; set; }
//    public int TransactionId { get; set; }
//    public int AccountId { get; set; }
//    public decimal Amount { get; set; }
//    public Account? Account { get; set; }
//    public Transaction? Transaction { get; set; }