using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountEmailBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<AccountEmail> accountEmailBuilder)
        {
            accountEmailBuilder.ToTable("account_emails");

            accountEmailBuilder.HasKey(accountEmail => accountEmail.Id);

            accountEmailBuilder.Property(accountEmail => accountEmail.Id).Has(order: 0);
            accountEmailBuilder.Property(accountEmail => accountEmail.AccountId).Has(order: 1);
            accountEmailBuilder.Property(accountEmail => accountEmail.Email)!.Has(maxLength: 256, order: 2);
            accountEmailBuilder.Property(accountEmail => accountEmail.ConfirmationCode).Has(maxLength: 256, order: 3);
            accountEmailBuilder.Property(accountEmail => accountEmail.EmailConfirmed).Has(order: 4);
            accountEmailBuilder.Property(accountEmail => accountEmail.NormalizedEmail)!.Has(maxLength: 256, order: 5);
            accountEmailBuilder.Property(accountEmail => accountEmail.CreatedAtUtc).Has(order: 6);
            accountEmailBuilder.Property(accountEmail => accountEmail.UpdatedAtUtc).Has(order: 7);

            accountEmailBuilder.HasOneWithMany(accountEmail => accountEmail.Account, account => account.Emails, accountEmail => accountEmail.AccountId, DeleteBehavior.Cascade, required: false);

            accountEmailBuilder.HasIndex(accountEmail => accountEmail.AccountId).HasDatabaseName("fk_account_emails_accounts_account_id");
            accountEmailBuilder.HasIndex(accountEmail => accountEmail.NormalizedEmail).IsUnique();
            accountEmailBuilder.HasIndex(accountEmail => new { accountEmail.AccountId, accountEmail.CreatedAtUtc }).HasFilter($"{accountEmailBuilder.GetColumnName(nameof(AccountEmail.AccountId))} IS NULL").HasDatabaseName("ix_account_emails_null_account_id_created_at_utc");
        }
    }
}
