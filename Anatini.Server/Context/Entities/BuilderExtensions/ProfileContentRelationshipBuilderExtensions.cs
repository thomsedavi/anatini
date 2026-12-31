using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileContentRelationshipBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<ProfileContentRelationship> profileContentRelationshipBuilder)
        {
            profileContentRelationshipBuilder.ToTable("profile_content_relationships");

            profileContentRelationshipBuilder.HasKey(profileContentRelationship => new { profileContentRelationship.SourceProfileId, profileContentRelationship.TargetContentId, profileContentRelationship.Label });

            profileContentRelationshipBuilder.Property(profileContentRelationship => profileContentRelationship.SourceProfileId).Has(order: 0);
            profileContentRelationshipBuilder.Property(profileContentRelationship => profileContentRelationship.TargetContentId).Has(order: 1);
            profileContentRelationshipBuilder.Property(profileContentRelationship => profileContentRelationship.Label).Has(order: 2);
            profileContentRelationshipBuilder.Property(profileContentRelationship => profileContentRelationship.CreatedAtUtc).Has(order: 3);

            profileContentRelationshipBuilder.HasOneWithMany(profileContentRelationship => profileContentRelationship.SourceProfile, profile => profile.GivenContentRelationships, profileContentRelationship => profileContentRelationship.SourceProfileId, DeleteBehavior.Restrict);
            profileContentRelationshipBuilder.HasOneWithMany(profileContentRelationship => profileContentRelationship.TargetContent, content => content.ReceivedProfileRelationships, profileContentRelationship => profileContentRelationship.TargetContentId, DeleteBehavior.Restrict);

            profileContentRelationshipBuilder.HasIndex(profileContentRelationship => new { profileContentRelationship.TargetContentId, profileContentRelationship.Label, profileContentRelationship.SourceProfileId });
        }
    }
}
