using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileSettingBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<ProfileSetting> profileSettingBuilder)
        {
            profileSettingBuilder.ToTable("profile_settings");

            profileSettingBuilder.HasKey(profileSetting => new { profileSetting.ProfileId, profileSetting.Key });

            profileSettingBuilder.Property(profileSetting => profileSetting.ProfileId).Has(order: 0);
            profileSettingBuilder.Property(profileSetting => profileSetting.Key)!.Has(maxLength: 256, order: 1);
            profileSettingBuilder.Property(profileSetting => profileSetting.Value)!.Has(maxLength: 256, order: 2);

            profileSettingBuilder.HasOneWithMany(profileSetting => profileSetting.Profile, profile => profile.Settings, profileSetting => profileSetting.ProfileId, DeleteBehavior.Cascade);
        }
    }
}
