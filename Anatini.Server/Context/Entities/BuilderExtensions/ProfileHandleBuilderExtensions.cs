using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileHandleBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<ProfileHandle> profileHandleBuilder)
        {
            profileHandleBuilder.ToTable("profile_handles");

            profileHandleBuilder.HasKey(profileHandle => profileHandle.Id);

            profileHandleBuilder.Property(profileHandle => profileHandle.Id).Has(order: 0);
            profileHandleBuilder.Property(profileHandle => profileHandle.ProfileId).Has(order: 1);
            profileHandleBuilder.Property(profileHandle => profileHandle.Type).Has(order: 2);
            profileHandleBuilder.Property(profileHandle => profileHandle.Handle)!.Has(maxLength: 256, order: 3);
            profileHandleBuilder.Property(profileHandle => profileHandle.CreatedAtUtc).Has(order: 4);

            profileHandleBuilder.HasOneWithMany(profileHandle => profileHandle.Profile, profile => profile.Handles, profileHandle => profileHandle.ProfileId, DeleteBehavior.Cascade);

            profileHandleBuilder.HasIndex(profileHandle => new { profileHandle.Type, profileHandle.Handle }).IsUnique();
        }
    }
}
