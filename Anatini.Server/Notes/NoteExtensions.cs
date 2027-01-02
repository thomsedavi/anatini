using Anatini.Server.Contents;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Notes;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Utils;

namespace Anatini.Server.Notes
{
    public static class NoteExtensions
    {
        public static async Task<NoteResult> ToNoteResultAsync(this NoteDto note, IBlobService? blobService = null, ProfileSummaryDto? noteProfileSummary = null)
        {
            var publishedAtUtc = note.PublishedAtUtc ?? throw new InvalidOperationException();

            if (note is NoteWithProfileDto noteWithProfile)
            {
                noteProfileSummary ??= noteWithProfile.Profile;
            }

            var (isBookmarked, isHidden, isLiked, isCollected, isEditable, profileSummary) = await ContentHelper.GetContentDetails(note, noteProfileSummary, blobService);

            return new NoteResult
            {
                Id = note.Id,
                Profile = profileSummary,
                Handle = note.Handle,
                Body = note.Body,
                Visibility = note.Visibility.ToString(),
                Status = note.Status.ToString(),
                PublishedAtNz = publishedAtUtc.ConvertUtcToNz(),
                IsScheduled = publishedAtUtc > DateTime.UtcNow ? true : null,
                IsBookmarked = isBookmarked,
                IsHidden = isHidden,
                IsLiked = isLiked,
                IsCollected = isCollected,
                IsEditable = isEditable
            };
        }

        public static IQueryable<Note> ApplyFilters(this IQueryable<Note> notesQueryable, Guid? requesterProfileId = null, NotesQuery? notesQuery = null, Guid? notesProfileId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (requesterProfileId.HasValue)
            {
                notesQueryable = notesQueryable
                    .Where(note => (note.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (notesQuery != null)
                {
                    notesQueryable = notesQueryable
                        .ApplyContentsFilters(requesterProfileId.Value, notesQuery, notesProfileId);
                }
            }
            else
            {
                notesQueryable = notesQueryable
                    .Where(note => note.Visibility == Visibility.Public)
                    .Where(note => note.Status == Status.Published)
                    .Where(note => note.PublishedAtUtc < utcNow);
            }

            return notesQueryable;
        }
    }
}
