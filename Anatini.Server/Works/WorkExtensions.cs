using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
using Anatini.Server.Dtos.Works;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Utils;

namespace Anatini.Server.Works
{
    public static class WorkExtensions
    {
        public static async Task<WorkResult> ToWorkResultAsync(this WorkDto work, Guid? userId, IBlobService? blobService = null, UserSummaryDto? workUser = null, SpaceSummaryDto? workSpace = null)
        {
            if (work is WorkWithOwnersDto workWithOwners)
            {
                workUser ??= workWithOwners.User;
                workSpace ??= workWithOwners.Space;
            }

            var (isBookmarked, isHidden, isLiked, isCollected, isOwned, ownerSummary) = await ContentHelper.GetUserContentDetails(work, userId, workUser, workSpace, blobService);

            return new WorkResult
            {
                Id = work.Id,
                Owner = ownerSummary,
                Handle = work.Handle,
                Title = work.Title ?? throw new InvalidOperationException(),
                Body = work.Body,
                Visibility = work.Visibility.ToString(),
                Status = work.Status.ToString(),
                PublishedAtNz = work.PublishedAtUtc?.ConvertUtcToNz(),
                IsScheduled = work.PublishedAtUtc.HasValue ? work.PublishedAtUtc > DateTime.UtcNow : null,
                IsBookmarked = isBookmarked,
                IsHidden = isHidden,
                IsLiked = isLiked,
                IsCollected = isCollected,
                IsOwned = isOwned
            };
        }

        [Obsolete("Retrieve entity as DTO before converting to result")]
        public static async Task<WorkResult> ToWorkResultAsync(this Work work, Guid? userId, IBlobService? blobService = null, ApplicationUser? workUser = null, Space? workSpace = null)
        {
            workUser ??= work.User;
            workSpace ??= work.Space;

            var (isBookmarked, isHidden, isLiked, isCollected, isOwned, ownerSummary) = await ContentHelper.GetUserContentDetails(work, userId, workUser, workSpace, blobService);

            return new WorkResult
            {
                Id = work.Id,
                Owner = ownerSummary,
                Handle = work.Handle,
                Title = work.Title ?? throw new InvalidOperationException(),
                Body = work.Body,
                Visibility = work.Visibility.ToString(),
                Status = work.Status.ToString(),
                PublishedAtNz = work.PublishedAtUtc?.ConvertUtcToNz(),
                IsScheduled = work.PublishedAtUtc.HasValue ? work.PublishedAtUtc > DateTime.UtcNow : null,
                IsBookmarked = isBookmarked,
                IsHidden = isHidden,
                IsLiked = isLiked,
                IsCollected = isCollected,
                IsOwned = isOwned
            };
        }
    }
}
