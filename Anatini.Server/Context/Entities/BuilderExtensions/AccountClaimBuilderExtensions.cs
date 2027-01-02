using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountClaimBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<AccountClaim> accountClaimBuilder)
        {
            accountClaimBuilder.ToTable("account_claims");

            accountClaimBuilder.HasKey(accountClaim => accountClaim.Id);

            accountClaimBuilder.Property(accountClaim => accountClaim.Id).Has(order: 0);
            accountClaimBuilder.Property(accountClaim => accountClaim.UserId).Has(name: "account_id", order: 1);
            accountClaimBuilder.Property(accountClaim => accountClaim.ClaimType).Has(order: 2);
            accountClaimBuilder.Property(accountClaim => accountClaim.ClaimValue).Has(order: 3);

            accountClaimBuilder.HasOneWithMany(accountClaim => accountClaim.Account, account => account.Claims, accountClaim => accountClaim.UserId, DeleteBehavior.Cascade).HasConstraintName("fk_account_claims_accounts_account_id");

            accountClaimBuilder.HasIndex(accountClaim => accountClaim.UserId).HasDatabaseName("ix_account_claims_account_id");
        }
    }
}
