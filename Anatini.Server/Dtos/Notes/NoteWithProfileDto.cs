using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Notes
{
    public class NoteWithProfileDto : NoteDto, IProjectable<Note, NoteWithProfileDto>
    {
        public ProfileSummaryDto? Profile { get; set; }

        public static new Expression<Func<Note, NoteWithProfileDto>> Projection =>
            note => new NoteWithProfileDto
            {
                Id = note.Id,
                ProfileId = note.ProfileId,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc,
                Profile = note.Profile != null 
                    ? new ProfileSummaryDto
                    {
                        Id = note.Profile.Id,
                        Type = note.Profile.Type,
                        Handle = note.Profile.Handle,
                        Name = note.Profile.Name,
                        Visibility = note.Profile.Visibility,
                        IconImage = note.Profile.Images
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

        public static new Expression<Func<Note, NoteWithProfileDto>> ProjectionWithRelationships(Guid sourceAccountId, Guid sourceProfileId) =>
            note => new NoteWithProfileDto
            {
                Id = note.Id,
                ProfileId = note.ProfileId,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc,
                Profile = note.Profile != null 
                    ? new ProfileSummaryDto
                    {
                        Id = note.Profile.Id,
                        Type= note.Profile.Type,
                        Handle = note.Profile.Handle,
                        Name = note.Profile.Name,
                        Visibility = note.Profile.Visibility,
                        IconImage = note.Profile.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        ReceivedAccountRelationships = note.Profile.ReceivedAccountRelationships
                           .Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == sourceAccountId)
                           .Select(accountProfileRelationship => new AccountProfileRelationshipSummaryDto
                           {
                               Label = accountProfileRelationship.Label
                           })
                           .ToList(),
                        ReceivedProfileRelationships = note.Profile.ReceivedProfileRelationships
                           .Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == sourceProfileId)
                           .Select(profileProfileRelationship => new ProfileProfileRelationshipSummaryDto
                           {
                               Label = profileProfileRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                ReceivedProfileRelationships = note.ReceivedProfileRelationships
                    .Where(profileContentRelationship => profileContentRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileContentRelationship => new ProfileContentRelationshipSummaryDto
                    {
                        Label = profileContentRelationship.Label
                    })
                    .ToList()
            };
    }
}
