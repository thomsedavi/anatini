using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Enums;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos
{
    public class SpaceSummaryDto : IProjectable<Space, SpaceSummaryDto>
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public required Visibility Visibility { get; set; }
        public ImageDto? IconImage { get; set; }
        public ICollection<UserSpaceRelationshipSummaryDto>? UserRelationships { get; set; }

        public static Expression<Func<Space, SpaceSummaryDto>> Projection =>
            space => new SpaceSummaryDto
            {
                Id = space.Id,
                Handle = space.Handle,
                Name = space.Name,
                Visibility = space.Visibility,
                IconImage = space.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault()
            };

        public static Expression<Func<Space, SpaceSummaryDto>> ProjectionWithRelationships =>
            space => new SpaceSummaryDto
            {
                Id = space.Id,
                Handle = space.Handle,
                Name = space.Name,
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
                UserRelationships = space.UserRelationships
                    .Select(userSpaceRelationship => new UserSpaceRelationshipSummaryDto
                    {
                        Label = userSpaceRelationship.Label
                    })
                    .ToList()
            };
    }
}
