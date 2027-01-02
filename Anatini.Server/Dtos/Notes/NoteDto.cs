using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Content;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Notes
{
    public class NoteDto : ContentDto, IProjectable<Note, NoteDto>
    {
        public static Expression<Func<Note, NoteDto>> Projection =>
            note => new NoteDto
            {
                Id = note.Id,
                ProfileId = note.ProfileId,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc
            };

        public static Expression<Func<Note, NoteDto>> ProjectionWithRelationships(Guid _, Guid sourceProfileId) =>
            note => new NoteDto
            {
                Id = note.Id,
                ProfileId = note.ProfileId,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc,
                ReceivedProfileRelationships = note.ReceivedProfileRelationships
                    .Where(profileContentRelationship => profileContentRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileContentRelationship => new ProfileContentRelationshipSummaryDto
                    {
                        Label = profileContentRelationship.Label
                    })
                    .ToList()
            };

        public static readonly Func<Note, NoteDto> CompiledMap = Projection.Compile();

        public static NoteDto FromEntity(Note note) => CompiledMap(note);
    }
}
