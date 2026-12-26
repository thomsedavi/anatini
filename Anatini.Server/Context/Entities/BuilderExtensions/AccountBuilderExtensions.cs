using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<Account> accountBuilder)
        {
            accountBuilder.ToTable("accounts");

            accountBuilder.HasKey(account => account.Id);

            accountBuilder.Property(account => account.Id).Has(order: 0);
            accountBuilder.Property(account => account.Email).Has(order: 1);
            accountBuilder.Property(account => account.PhoneNumber).Has(order: 2);
            accountBuilder.Property(account => account.UserName).Has(order: 3);
            accountBuilder.Property(account => account.PasswordHash).Has(order: 4);
            accountBuilder.Property(account => account.SecurityStamp).Has(order: 5);
            accountBuilder.Property(account => account.TwoFactorEnabled).Has(order: 6);
            accountBuilder.Property(account => account.LockoutEnd).Has(order: 7);
            accountBuilder.Property(account => account.LockoutEnabled).Has(order: 8);
            accountBuilder.Property(account => account.AccessFailedCount).Has(order: 9);
            accountBuilder.Property(account => account.ConcurrencyStamp).Has(order: 10).IsConcurrencyToken();
            accountBuilder.Property(account => account.EmailConfirmed).Has(order: 11);
            accountBuilder.Property(account => account.PhoneNumberConfirmed).Has(order: 12);
            accountBuilder.Property(account => account.NormalizedEmail).Has(maxLength: 255, order: 13);
            accountBuilder.Property(account => account.NormalizedUserName).Has(maxLength: 255, order: 14);
            accountBuilder.Property(account => account.CreatedAtUtc).Has(order: 15);
            accountBuilder.Property(account => account.UpdatedAtUtc).Has(order: 16);

            accountBuilder.HasIndex(account => account.NormalizedEmail).IsUnique().HasDatabaseName("ix_accounts_normalized_email");
            accountBuilder.HasIndex(account => account.NormalizedUserName).IsUnique().HasDatabaseName("ix_accounts_normalized_user_name");
        }
    }
}
