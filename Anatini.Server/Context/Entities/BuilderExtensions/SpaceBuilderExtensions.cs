using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Anatini.Server.Context.Entities.BuilderExtensions
{
    public static class SpaceBuilderExtensions
    {
        public static void Configure(this EntityTypeBuilder<Space> spaceBuilder)
        {
            spaceBuilder.ToTable("spaces");

            spaceBuilder.Property(space => space.Id).Has(order: 0);
        }
    }
}
