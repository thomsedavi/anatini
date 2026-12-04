using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos
{
    public class UserSummaryDto : IProjectable<ApplicationUser, UserSummaryDto>
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public required Visibility Visibility { get; set; }
        public ImageDto? IconImage { get; set; }
        public ICollection<UserUserRelationshipDto>? ReceivedUserRelationships { get; set; }

        public static Expression<Func<ApplicationUser, UserSummaryDto>> Projection =>
            user => new UserSummaryDto
            {
                Id = user.Id,
                Handle = user.Handle,
                Name = user.Name,
                Visibility = user.Visibility,
                IconImage = user.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault()
            };

        public static Expression<Func<ApplicationUser, UserSummaryDto>> ProjectionWithRelationships =>
            user => new UserSummaryDto
            {
                Id = user.Id,
                Handle = user.Handle,
                Name = user.Name,
                Visibility = user.Visibility,
                ReceivedUserRelationships = user.ReceivedUserRelationships
                    .Select(u => new UserUserRelationshipDto
                    {
                        Label = u.Label
                    })
                    .ToList(),
                IconImage = user.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault()
            };
    }

    public class UserSpaceRelationshipDto
    {
        public required UserSpaceRelationshipLabel Label { get; set; }
    }

    public class UserUserRelationshipDto
    {
        public required UserUserRelationshipLabel Label { get; set; }
    }

    public class UserContentRelationshipDto
    {
        public required UserContentRelationshipLabel Label { get; set; }
    }
}
