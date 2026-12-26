using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileImageBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<ProfileImage> profileImageBuilder)
        {
            profileImageBuilder.ToTable("profile_images");

            profileImageBuilder.HasKey(profileImage => new { profileImage.ProfileId, profileImage.Handle });

            profileImageBuilder.Property(profileImage => profileImage.ProfileId).Has(order: 0);
            profileImageBuilder.Property(profileImage => profileImage.Handle)!.Has(maxLength: 255, order: 1);
            profileImageBuilder.Property(profileImage => profileImage.BlobName)!.Has(maxLength: 255, order: 2);
            profileImageBuilder.Property(profileImage => profileImage.BlobContainerName)!.Has(maxLength: 255, order: 3);
            profileImageBuilder.Property(profileImage => profileImage.AltText).Has(maxLength: 511, order: 4);
            profileImageBuilder.Property(profileImage => profileImage.CreatedAtUtc).Has(order: 5);
            profileImageBuilder.Property(profileImage => profileImage.UpdatedAtUtc).Has(order: 6);

            profileImageBuilder.HasOneWithMany(profileImage => profileImage.Profile, profile => profile.Images, profileImage => profileImage.ProfileId, DeleteBehavior.Restrict);
        }
    }
}
