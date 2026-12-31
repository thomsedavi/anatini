using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileProfileRelationshipBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<ProfileProfileRelationship> profileProfileBuilder)
        {
            profileProfileBuilder.ToTable("profile_profile_relationships");

            profileProfileBuilder.HasKey(profileProfileRelationship => new { profileProfileRelationship.SourceProfileId, profileProfileRelationship.TargetProfileId, profileProfileRelationship.Label });

            profileProfileBuilder.Property(profileProfileRelationship => profileProfileRelationship.SourceProfileId).Has(order: 0);
            profileProfileBuilder.Property(profileProfileRelationship => profileProfileRelationship.TargetProfileId).Has(order: 1);
            profileProfileBuilder.Property(profileProfileRelationship => profileProfileRelationship.Label).Has(order: 2);
            profileProfileBuilder.Property(profileProfileRelationship => profileProfileRelationship.CreatedAtUtc).Has(order: 3);

            profileProfileBuilder.HasOneWithMany(profileProfileRelationship => profileProfileRelationship.SourceProfile, profile => profile.GivenProfileRelationships, profileProfileRelationship => profileProfileRelationship.SourceProfileId, DeleteBehavior.Restrict);
            profileProfileBuilder.HasOneWithMany(profileProfileRelationship => profileProfileRelationship.TargetProfile, profile => profile.ReceivedProfileRelationships, profileProfileRelationship => profileProfileRelationship.TargetProfileId, DeleteBehavior.Restrict);

            profileProfileBuilder.HasIndex(profileProfileRelationship => new { profileProfileRelationship.TargetProfileId, profileProfileRelationship.Label, profileProfileRelationship.SourceProfileId });
        }
    }
}
