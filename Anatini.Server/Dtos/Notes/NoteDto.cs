using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Notes
{
    public class NoteDto : ContentDto, IProjectable<Note, NoteDto>
    {
        public static Expression<Func<Note, NoteDto>> Projection =>
            note => new NoteDto
            {
                Id = note.Id,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc
            };

        public static Expression<Func<Note, NoteDto>> ProjectionWithRelationships =>
            note => new NoteDto
            {
                Id = note.Id,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc,
                UserRelationships = note.UserRelationships
                    .Select(u => new UserContentRelationshipDto
                    {
                        Label = u.Label
                    })
                    .ToList()
            };
    }
}
