using Anatini.Server.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountProfileRelationshipBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<AccountProfileRelationship> accountProfileRelationshipBuilder)
        {
            var label = accountProfileRelationshipBuilder.GetColumnName(nameof(AccountProfileRelationship.Label));

            var isActiveLabel = (int)AccountProfileRelationshipLabel.IsActive;

            accountProfileRelationshipBuilder.ToTable("account_profile_relationships");

            accountProfileRelationshipBuilder.HasKey(accountProfileRelationship => new { accountProfileRelationship.SourceAccountId, accountProfileRelationship.TargetProfileId, accountProfileRelationship.Label });

            accountProfileRelationshipBuilder.Property(accountProfileRelationship => accountProfileRelationship.SourceAccountId).Has(order: 0);
            accountProfileRelationshipBuilder.Property(accountProfileRelationship => accountProfileRelationship.TargetProfileId).Has(order: 1);
            accountProfileRelationshipBuilder.Property(accountProfileRelationship => accountProfileRelationship.Label).Has(order: 2);
            accountProfileRelationshipBuilder.Property(accountProfileRelationship => accountProfileRelationship.CreatedAtUtc).Has(order: 3);

            accountProfileRelationshipBuilder.HasOneWithMany(accountProfileRelationship => accountProfileRelationship.SourceAccount, account => account.GivenProfileRelationships, accountProfileRelationship => accountProfileRelationship.SourceAccountId, DeleteBehavior.Restrict);
            accountProfileRelationshipBuilder.HasOneWithMany(accountProfileRelationship => accountProfileRelationship.TargetProfile, profile => profile.ReceivedAccountRelationships, accountProfileRelationship => accountProfileRelationship.TargetProfileId, DeleteBehavior.Restrict);

            accountProfileRelationshipBuilder.HasIndex(accountProfileRelationship => new { accountProfileRelationship.TargetProfileId, accountProfileRelationship.Label, accountProfileRelationship.SourceAccountId });
            accountProfileRelationshipBuilder.HasIndex(accountProfileRelationship => new { accountProfileRelationship.SourceAccountId, accountProfileRelationship.Label }, "ix_account_profile_relationships_source_account_id_is_active").IsUnique().HasFilter($"{label} = {isActiveLabel}").IncludeProperties(accountProfileRelationship => accountProfileRelationship.TargetProfileId).HasDatabaseName("ix_account_profile_relationships_source_account_id_is_active");
        }
    }
}
