using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Works
{
    public class WorkWithProfileDto : WorkDto, IProjectable<Work, WorkWithProfileDto>
    {
        public ProfileSummaryDto? Profile { get; set; }

        public static new Expression<Func<Work, WorkWithProfileDto>> Projection =>
            work => new WorkWithProfileDto
            {
                Id = work.Id,
                ProfileId = work.ProfileId,
                Handle = work.Handle,
                Title = work.Title,
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc,
                Profile = work.Profile != null
                    ? new ProfileSummaryDto
                    {
                        Id = work.Profile.Id,
                        Type = work.Profile.Type,
                        Handle = work.Profile.Handle,
                        Name = work.Profile.Name,
                        Visibility = work.Profile.Visibility,
                        IconImage = work.Profile.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault()
                    }
                    : null
            };

        public static new Expression<Func<Work, WorkWithProfileDto>> ProjectionWithRelationships(Guid sourceAccountId, Guid sourceProfileId) =>
            work => new WorkWithProfileDto
            {
                Id = work.Id,
                ProfileId = work.ProfileId,
                Handle = work.Handle,
                Title = work.Title,
                Body = work.Body,
                Status = work.Status,
                Visibility = work.Visibility,
                PublishedAtUtc = work.PublishedAtUtc,
                Profile = work.Profile != null
                    ? new ProfileSummaryDto
                    {
                        Id = work.Profile.Id,
                        Type = work.Profile.Type,
                        Handle = work.Profile.Handle,
                        Name = work.Profile.Name,
                        Visibility = work.Profile.Visibility,
                        IconImage = work.Profile.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        ReceivedAccountRelationships = work.Profile.ReceivedAccountRelationships
                           .Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == sourceAccountId)
                           .Select(accountProfileRelationship => new AccountProfileRelationshipSummaryDto
                           {
                               Label = accountProfileRelationship.Label
                           })
                           .ToList(),
                        ReceivedProfileRelationships = work.Profile.ReceivedProfileRelationships
                           .Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == sourceProfileId)
                           .Select(profileProfileRelationship => new ProfileProfileRelationshipSummaryDto
                           {
                               Label = profileProfileRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                ReceivedProfileRelationships = work.ReceivedProfileRelationships
                    .Where(profileContentRelationship => profileContentRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileContentRelationship => new ProfileContentRelationshipSummaryDto
                    {
                        Label = profileContentRelationship.Label
                    })
                    .ToList()
            };
    }
}
