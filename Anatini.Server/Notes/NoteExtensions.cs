using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
using Anatini.Server.Dtos.Notes;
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

            var (isBookmarked, isHidden, isLiked, isCollected, isOwned, owner) = await ContentHelper.GetUserContentDetails(note, userId, noteUser, noteSpace, blobService);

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
                IsOwned = isOwned
            };
        }

        [Obsolete("Retrieve entity as DTO before converting to result")]
        public static async Task<NoteResult> ToNoteResultAsync(this Note note, Guid? userId, IBlobService? blobService = null, ApplicationUser? noteUser = null, Space? noteSpace = null)
        {
            var publishedAtUtc = note.PublishedAtUtc ?? throw new InvalidOperationException();

            noteUser ??= note.User;
            noteSpace ??= note.Space;

            var (isBookmarked, isHidden, isLiked, isCollected, isOwned, owner) = await ContentHelper.GetUserContentDetails(note, userId, noteUser, noteSpace, blobService);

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
                IsOwned = isOwned
            };
        }
    }
}
