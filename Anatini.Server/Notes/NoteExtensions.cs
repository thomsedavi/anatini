using Anatini.Server.Contents;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
using Anatini.Server.Dtos.Notes;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Utils;

namespace Anatini.Server.Notes
{
    public static class NoteExtensions
    {
        public static async Task<NoteResult> ToNoteResultAsync(this NoteDto note, Guid? userId, IBlobService? blobService = null, UserSummaryDto? noteUser = null, SpaceSummaryDto? noteSpace = null)
        {
            var publishedAtUtc = note.PublishedAtUtc ?? throw new InvalidOperationException();

            if (note is NoteWithOwnersDto noteWithOwners)
            {
                noteUser ??= noteWithOwners.User;
                noteSpace ??= noteWithOwners.Space;
            }

            var (isBookmarked, isHidden, isLiked, isCollected, isEditable, owner) = await ContentHelper.GetUserContentDetails(note, userId, noteUser, noteSpace, blobService);

            return new NoteResult
            {
                Id = note.Id,
                Owner = owner,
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

        public static IQueryable<Note> ApplyFilters(this IQueryable<Note> notesQueryable, Guid? sourceUserId = null, NotesQuery? notesQuery = null, Guid? notesUserId = null, Guid? notesSpaceId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (sourceUserId.HasValue)
            {
                notesQueryable = notesQueryable
                    .Where(note => (note.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (notesQuery != null)
                {
                    notesQueryable = notesQueryable
                        .ApplyContentsFilters(sourceUserId.Value, notesQuery, notesUserId, notesSpaceId);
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
