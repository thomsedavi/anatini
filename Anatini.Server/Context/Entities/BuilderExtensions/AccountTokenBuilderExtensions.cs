using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountTokenBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<AccountToken> accountTokenBuilder)
        {
            accountTokenBuilder.ToTable("account_tokens");

            accountTokenBuilder.HasKey(accountToken => new { accountToken.UserId, accountToken.LoginProvider, accountToken.Name });

            accountTokenBuilder.Property(accountToken => accountToken.UserId).Has(name: "account_id", order: 0);
            accountTokenBuilder.Property(accountToken => accountToken.LoginProvider)!.Has(order: 1);
            accountTokenBuilder.Property(accountToken => accountToken.Name)!.Has(order: 2);
            accountTokenBuilder.Property(accountToken => accountToken.Value).Has(order: 3);

            accountTokenBuilder.HasOneWithMany(accountToken => accountToken.Account, account => account.Tokens, accountToken => accountToken.UserId, DeleteBehavior.Cascade).HasConstraintName("fk_account_tokens_accounts_account_id");
        }
    }
}
