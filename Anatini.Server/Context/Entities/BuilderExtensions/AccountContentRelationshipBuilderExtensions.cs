using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class AccountContentRelationshipBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<AccountContentRelationship> accountContentBuilder)
        {
            accountContentBuilder.ToTable("account_content_relationships");

            accountContentBuilder.HasKey(accountContentRelationship => new { accountContentRelationship.SourceAccountId, accountContentRelationship.TargetContentId, accountContentRelationship.Label });

            accountContentBuilder.Property(accountContentRelationship => accountContentRelationship.SourceAccountId).Has(order: 0);
            accountContentBuilder.Property(accountContentRelationship => accountContentRelationship.TargetContentId).Has(order: 1);
            accountContentBuilder.Property(accountContentRelationship => accountContentRelationship.Label).Has(order: 2);
            accountContentBuilder.Property(accountContentRelationship => accountContentRelationship.CreatedAtUtc).Has(order: 3);

            accountContentBuilder.HasOneWithMany(accountContentRelationship => accountContentRelationship.SourceAccount, account => account.ContentRelationships, accountContentRelationship => accountContentRelationship.SourceAccountId, DeleteBehavior.Restrict);
            accountContentBuilder.HasOneWithMany(accountContentRelationship => accountContentRelationship.TargetContent, activity => activity.AccountRelationships, accountContentRelationship => accountContentRelationship.TargetContentId, DeleteBehavior.Restrict);

            accountContentBuilder.HasIndex(accountContentRelationship => new { accountContentRelationship.TargetContentId, accountContentRelationship.Label, accountContentRelationship.SourceAccountId });
        }
    }
}
