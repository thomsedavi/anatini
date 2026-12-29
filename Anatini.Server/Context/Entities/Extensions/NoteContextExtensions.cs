using Anatini.Server.Enums;
using Anatini.Server.Utils;

namespace Anatini.Server.Context.Entities.Extensions
{
    public static class NoteContextExtensions
    {
        public static Note AddProfileNoteAsync(this ApplicationDbContext context, string body, Visibility visibility, Guid profileId, Status status, DateTime utcNow, string? handle = null, DateTime? publishedAtNZ = null)
        {
            var noteId = Guid.CreateVersion7();
        
            var publishedatUtc = utcNow;
        
            if (publishedAtNZ.HasValue)
            {
                publishedatUtc = publishedAtNZ.Value.ConvertNzToUtc();
            }

            var note = new Note
            {
                Id = noteId,
                ProfileId = profileId,
                Type = ContentType.Note,
                Handle = handle ?? noteId.ToString(),
                Body = body,
                Visibility = visibility,
                Status = status,
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                PublishedAtUtc = publishedatUtc.Truncate(),
                TimeZoneId = "Pacific/Auckland",
                CreatedAtUtc = utcNow,
                UpdatedAtUtc = utcNow
            };
        
            context.Add(note);
        
            return note;
        }
    }
}
