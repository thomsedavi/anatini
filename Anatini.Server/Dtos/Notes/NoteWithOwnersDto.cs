using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Notes
{
    public class NoteWithOwnersDto : NoteDto, IProjectable<Note, NoteWithOwnersDto>
    {
        public UserSummaryDto? User { get; set; }
        public SpaceSummaryDto? Space { get; set; }

        public static new Expression<Func<Note, NoteWithOwnersDto>> Projection =>
            note => new NoteWithOwnersDto
            {
                Id = note.Id,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc,
                User = note.User != null 
                    ? new UserSummaryDto
                    {
                        Id = note.User.Id,
                        Handle = note.User.Handle,
                        Name = note.User.Name,
                        Visibility = note.User.Visibility,
                        IconImage = note.User.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault()
                    }
                    : null,
                Space = note.Space != null
                    ? new SpaceSummaryDto
                    {
                        Id = note.Space.Id,
                        Handle = note.Space.Handle,
                        Name = note.Space.Name,
                        Visibility = note.Space.Visibility,
                        IconImage = note.Space.Images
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

        public static new Expression<Func<Note, NoteWithOwnersDto>> ProjectionWithRelationships =>
            note => new NoteWithOwnersDto
            {
                Id = note.Id,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc,
                User = note.User != null 
                    ? new UserSummaryDto
                    {
                        Id = note.User.Id,
                        Handle = note.User.Handle,
                        Name = note.User.Name,
                        Visibility = note.User.Visibility,
                        IconImage = note.User.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        ReceivedUserRelationships = note.User.ReceivedUserRelationships
                           .Select(userUserRelationship => new UserUserRelationshipSummaryDto
                           {
                               Label = userUserRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                Space = note.Space != null
                    ? new SpaceSummaryDto
                    {
                        Id = note.Space.Id,
                        Handle = note.Space.Handle,
                        Name = note.Space.Name,
                        Visibility = note.Space.Visibility,
                        IconImage = note.Space.Images
                            .Where(image => image.Handle == "icon")
                            .Select(image => new ImageDto
                            {
                                BlobName = image.BlobName,
                                BlobContainerName = image.BlobContainerName,
                                AltText = image.AltText
                            })
                            .FirstOrDefault(),
                        UserRelationships = note.Space.UserRelationships
                           .Select(userSpaceRelationship => new UserSpaceRelationshipSummaryDto
                           {
                               Label = userSpaceRelationship.Label
                           })
                           .ToList()
                    }
                    : null,
                UserRelationships = note.UserRelationships
                    .Select(userContentRelationship => new UserContentRelationshipSummaryDto
                    {
                        Label = userContentRelationship.Label
                    })
                    .ToList()
            };
    }
}
