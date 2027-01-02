using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountLoginBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<AccountLogin> accountLoginBuilder)
        {
            accountLoginBuilder.ToTable("account_logins");

            accountLoginBuilder.HasKey(accountLogin => new { accountLogin.LoginProvider, accountLogin.ProviderKey });

            accountLoginBuilder.Property(accountLogin => accountLogin.LoginProvider)!.Has(order: 0);
            accountLoginBuilder.Property(accountLogin => accountLogin.ProviderKey)!.Has(order: 1);
            accountLoginBuilder.Property(accountLogin => accountLogin.ProviderDisplayName).Has(order: 2);
            accountLoginBuilder.Property(accountLogin => accountLogin.UserId).Has(name: "account_id", order: 3);

            accountLoginBuilder.HasOneWithMany(accountLogin => accountLogin.Account, account => account.Logins, accountLogin => accountLogin.UserId, DeleteBehavior.Cascade).HasConstraintName("fk_account_logins_accounts_account_id");

            accountLoginBuilder.HasIndex(accountLogin => accountLogin.UserId).HasDatabaseName("ix_account_logins_account_id");
        }
    }
}
