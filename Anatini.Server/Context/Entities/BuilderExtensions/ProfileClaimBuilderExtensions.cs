using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileClaimBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<ProfileClaim> profileClaimBuilder)
        {
            profileClaimBuilder.ToTable("profile_claims");

            profileClaimBuilder.HasKey(profileClaim => profileClaim.Id);

            profileClaimBuilder.Property(profileClaim => profileClaim.Id).Has(order: 0);
            profileClaimBuilder.Property(profileClaim => profileClaim.ProfileId).Has(order: 1);
            profileClaimBuilder.Property(profileClaim => profileClaim.ClaimType).Has(order: 2);
            profileClaimBuilder.Property(profileClaim => profileClaim.ClaimValue).Has(order: 3);

            profileClaimBuilder.HasOneWithMany(profileClaim => profileClaim.Profile, profile => profile.Claims, profileClaim => profileClaim.ProfileId, DeleteBehavior.Cascade);
        }
    }
}
