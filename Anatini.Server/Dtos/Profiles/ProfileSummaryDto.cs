using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Enums;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Profiles
{
    public class ProfileSummaryDto : IProjectable<Profile, ProfileSummaryDto>
    {
        public required Guid Id { get; set; }
        public required ProfileType Type { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public required Visibility Visibility { get; set; }
        public ImageDto? IconImage { get; set; }
        public ICollection<AccountProfileRelationshipSummaryDto>? ReceivedAccountRelationships { get; set; }
        public ICollection<ProfileProfileRelationshipSummaryDto>? ReceivedProfileRelationships { get; set; }

        public static Expression<Func<Profile, ProfileSummaryDto>> Projection =>
            profile => new ProfileSummaryDto
            {
                Id = profile.Id,
                Type = profile.Type,
                Handle = profile.Handle,
                Name = profile.Name,
                Visibility = profile.Visibility,
                IconImage = profile.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault()
            };

        public static Expression<Func<Profile, ProfileSummaryDto>> ProjectionWithRelationships(Guid sourceAccountId, Guid sourceProfileId) =>
            profile => new ProfileSummaryDto
            {
                Id = profile.Id,
                Type = profile.Type,
                Handle = profile.Handle,
                Name = profile.Name,
                Visibility = profile.Visibility,
                IconImage = profile.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault(),
                ReceivedAccountRelationships = profile.ReceivedAccountRelationships
                    .Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == sourceAccountId)
                    .Select(accountProfileRelationship => new AccountProfileRelationshipSummaryDto
                    {
                        Label = accountProfileRelationship.Label
                    })
                    .ToList(),
                ReceivedProfileRelationships = profile.ReceivedProfileRelationships
                    .Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileProfileRelationship => new ProfileProfileRelationshipSummaryDto
                    {
                        Label = profileProfileRelationship.Label
                    })
                    .ToList()
            };
    }
}
