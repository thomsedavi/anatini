using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Users
{
    public class UserDto : IProjectable<ApplicationUser, UserDto>
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public string? About { get; set; }
        public required Visibility Visibility { get; set; }
        public ImageDto? IconImage { get; set; }
        public required ICollection<UserSpaceRelationshipDto> SpaceRelationships { get; set; }
        public ICollection<UserUserRelationshipSummaryDto>? ReceivedUserRelationships { get; set; }

        public static Expression<Func<ApplicationUser, UserDto>> Projection =>
            user => new UserDto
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
                SpaceRelationships = user.SpaceRelationships
                    .Select(userSpaceRelationship => new UserSpaceRelationshipDto
                    {
                        Label = userSpaceRelationship.Label,
                        TargetSpace = new SpaceSummaryDto
                        {
                            Id = userSpaceRelationship.TargetSpace.Id,
                            Handle = userSpaceRelationship.TargetSpace.Handle,
                            Name = userSpaceRelationship.TargetSpace.Name,
                            Visibility = userSpaceRelationship.TargetSpace.Visibility
                        }
                    })
                    .ToList()
            };

        public static Expression<Func<ApplicationUser, UserDto>> ProjectionWithRelationships =>
            user => new UserDto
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
                SpaceRelationships = user.SpaceRelationships
                    .Select(userSpaceRelationship => new UserSpaceRelationshipDto
                    {
                        Label = userSpaceRelationship.Label,
                        TargetSpace = new SpaceSummaryDto
                        {
                            Id = userSpaceRelationship.TargetSpace.Id,
                            Handle = userSpaceRelationship.TargetSpace.Handle,
                            Name = userSpaceRelationship.TargetSpace.Name,
                            Visibility = userSpaceRelationship.TargetSpace.Visibility
                        }
                    })
                    .ToList(),
                ReceivedUserRelationships = user.ReceivedUserRelationships
                    .Select(userUserRelationship => new UserUserRelationshipSummaryDto
                    {
                        Label = userUserRelationship.Label
                    })
                    .ToList()
            };
    }

    public class UserSpaceRelationshipDto
    {
        public required UserSpaceRelationshipLabel Label { get; set; }
        public required SpaceSummaryDto TargetSpace { get; set; }
    }
}
