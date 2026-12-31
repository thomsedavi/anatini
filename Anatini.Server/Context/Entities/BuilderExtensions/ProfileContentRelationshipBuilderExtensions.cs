using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileContentRelationshipBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<ProfileContentRelationship> profileContentBuilder)
        {
            profileContentBuilder.ToTable("profile_content_relationships");

            profileContentBuilder.HasKey(profileContentRelationship => new { profileContentRelationship.SourceProfileId, profileContentRelationship.TargetContentId, profileContentRelationship.Label });

            profileContentBuilder.Property(profileContentRelationship => profileContentRelationship.SourceProfileId).Has(order: 0);
            profileContentBuilder.Property(profileContentRelationship => profileContentRelationship.TargetContentId).Has(order: 1);
            profileContentBuilder.Property(profileContentRelationship => profileContentRelationship.Label).Has(order: 2);
            profileContentBuilder.Property(profileContentRelationship => profileContentRelationship.CreatedAtUtc).Has(order: 3);

            profileContentBuilder.HasOneWithMany(profileContentRelationship => profileContentRelationship.SourceProfile, profile => profile.GivenContentRelationships, profileContentRelationship => profileContentRelationship.SourceProfileId, DeleteBehavior.Restrict);
            profileContentBuilder.HasOneWithMany(profileContentRelationship => profileContentRelationship.TargetContent, content => content.ReceivedProfileRelationships, profileContentRelationship => profileContentRelationship.TargetContentId, DeleteBehavior.Restrict);

            profileContentBuilder.HasIndex(profileContentRelationship => new { profileContentRelationship.TargetContentId, profileContentRelationship.Label, profileContentRelationship.SourceProfileId });
        }
    }
}
