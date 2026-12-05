using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Users
{
    public class UserSummaryDto : IProjectable<ApplicationUser, UserSummaryDto>
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public required Visibility Visibility { get; set; }
        public ImageDto? IconImage { get; set; }
        public ICollection<UserUserRelationshipSummaryDto>? ReceivedUserRelationships { get; set; }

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
                IconImage = user.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault(),
                ReceivedUserRelationships = user.ReceivedUserRelationships
                    .Select(userUserRelationship => new UserUserRelationshipSummaryDto
                    {
                        Label = userUserRelationship.Label
                    })
                    .ToList()
            };
    }

    public class UserSpaceRelationshipSummaryDto
    {
        public required UserSpaceRelationshipLabel Label { get; set; }
    }

    public class UserUserRelationshipSummaryDto
    {
        public required UserUserRelationshipLabel Label { get; set; }
    }

    public class UserContentRelationshipSummaryDto
    {
        public required UserContentRelationshipLabel Label { get; set; }
    }
}
