using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileProfileRelationshipBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<ProfileProfileRelationship> profileProfileRelationshipBuilder)
        {
            profileProfileRelationshipBuilder.ToTable("profile_profile_relationships");

            profileProfileRelationshipBuilder.HasKey(profileProfileRelationship => new { profileProfileRelationship.SourceProfileId, profileProfileRelationship.TargetProfileId, profileProfileRelationship.Label });

            profileProfileRelationshipBuilder.Property(profileProfileRelationship => profileProfileRelationship.SourceProfileId).Has(order: 0);
            profileProfileRelationshipBuilder.Property(profileProfileRelationship => profileProfileRelationship.TargetProfileId).Has(order: 1);
            profileProfileRelationshipBuilder.Property(profileProfileRelationship => profileProfileRelationship.Label).Has(order: 2);
            profileProfileRelationshipBuilder.Property(profileProfileRelationship => profileProfileRelationship.CreatedAtUtc).Has(order: 3);

            profileProfileRelationshipBuilder.HasOneWithMany(profileProfileRelationship => profileProfileRelationship.SourceProfile, profile => profile.GivenProfileRelationships, profileProfileRelationship => profileProfileRelationship.SourceProfileId, DeleteBehavior.Restrict);
            profileProfileRelationshipBuilder.HasOneWithMany(profileProfileRelationship => profileProfileRelationship.TargetProfile, profile => profile.ReceivedProfileRelationships, profileProfileRelationship => profileProfileRelationship.TargetProfileId, DeleteBehavior.Restrict);

            profileProfileRelationshipBuilder.HasIndex(profileProfileRelationship => new { profileProfileRelationship.TargetProfileId, profileProfileRelationship.Label, profileProfileRelationship.SourceProfileId });
        }
    }
}
