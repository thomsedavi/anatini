using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Spaces
{
    public class SpaceDto : ProfileDto, IProjectable<Space, SpaceDto>
    {
        public static Expression<Func<Space, SpaceDto>> Projection =>
            space => new SpaceDto
            {
                Id = space.Id,
                Handle = space.Handle,
                Name = space.Name,
                About = space.About,
                Visibility = space.Visibility,
                IconImage = space.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault(),
                Settings = space.Settings
                    .Select(setting => new ProfileSettingDto
                    {
                        Key = setting.Key,
                        Value = setting.Value
                    })
                    .ToList()
            };

        public static Expression<Func<Space, SpaceDto>> ProjectionWithRelationships =>
            space => new SpaceDto
            {
                Id = space.Id,
                Handle = space.Handle,
                Name = space.Name,
                About = space.About,
                Visibility = space.Visibility,
                IconImage = space.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault(),
                Settings = space.Settings
                    .Select(setting => new ProfileSettingDto
                    {
                        Key = setting.Key,
                        Value = setting.Value
                    })
                    .ToList(),
                ReceivedAccountRelationships = space.ReceivedAccountRelationships
                    .Select(accountProfileRelationship => new AccountProfileRelationshipSummaryDto
                    {
                        Label = accountProfileRelationship.Label
                    })
                    .ToList(),
                ReceivedProfileRelationships = space.ReceivedProfileRelationships
                    .Select(profileProfileRelationship => new ProfileProfileRelationshipSummaryDto
                    {
                        Label = profileProfileRelationship.Label
                    })
                    .ToList()
            };

        public static readonly Func<Space, SpaceDto> CompiledMap = Projection.Compile();

        public static SpaceDto FromEntity(Space space) => CompiledMap(space);
    }
}
