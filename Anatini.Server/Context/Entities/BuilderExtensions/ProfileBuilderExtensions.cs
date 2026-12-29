using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class ProfileBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<Profile> profileBuilder)
        {
            profileBuilder.ToTable("profiles");

            profileBuilder.HasKey(profile => profile.Id);

            profileBuilder.Property(profile => profile.Id).Has(order: 0);
            profileBuilder.Property(profile => profile.Type).Has(order: 1);
            profileBuilder.Property(profile => profile.Handle)!.Has(maxLength: 255, order: 2);
            profileBuilder.Property(profile => profile.Name)!.Has(maxLength: 255, order: 3);
            profileBuilder.Property(profile => profile.About).Has(maxLength: 511, order: 4);
            profileBuilder.Property(profile => profile.Visibility).Has(order: 5);
            profileBuilder.Property(profile => profile.CreatedAtUtc).Has(order: 6);
            profileBuilder.Property(profile => profile.UpdatedAtUtc).Has(order: 7);

            profileBuilder.HasIndex(profile => new { profile.Type, profile.Handle }).IsUnique();
        }
    }
}
