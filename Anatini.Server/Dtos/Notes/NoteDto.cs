using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Dtos.Content;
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

        public static Expression<Func<Note, NoteDto>> ProjectionWithRelationships =>
            note => new NoteDto
            {
                Id = note.Id,
                ProfileId = note.ProfileId,
                Handle = note.Handle,
                Body = note.Body,
                Status = note.Status,
                Visibility = note.Visibility,
                PublishedAtUtc = note.PublishedAtUtc,
                AccountRelationships = note.AccountRelationships
                    .Select(accountContentRelationship => new AccountContentRelationshipSummaryDto
                    {
                        Label = accountContentRelationship.Label
                    })
                    .ToList()
            };

        public static readonly Func<Note, NoteDto> CompiledMap = Projection.Compile();

        public static NoteDto FromEntity(Note note) => CompiledMap(note);
    }
}
