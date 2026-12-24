using Anatini.Server.Contents;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Dtos.Works;
using Anatini.Server.Enums;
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

            var (isBookmarked, isHidden, isLiked, isCollected, isEditable, ownerSummary) = await ContentHelper.GetUserContentDetails(work, userId, workUser, workSpace, blobService);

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
                IsEditable = isEditable
            };
        }

        public static IQueryable<Work> ApplyFilters(this IQueryable<Work> worksQueryable, Guid? sourceUserId = null, WorksQuery? worksQuery = null, Guid? worksUserId = null, Guid? worksSpaceId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (sourceUserId.HasValue)
            {
                worksQueryable = worksQueryable
                    .Where(work => (work.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (worksQuery != null)
                {
                    worksQueryable = worksQueryable
                        .ApplyContentsFilters(sourceUserId.Value, worksQuery, worksUserId, worksSpaceId);
                }
            }
            else
            {
                worksQueryable = worksQueryable
                    .Where(work => work.Visibility == Visibility.Public)
                    .Where(work => work.Status == Status.Published)
                    .Where(work => !work.PublishedAtUtc.HasValue || work.PublishedAtUtc.Value < utcNow);
            }

            return worksQueryable;
        }
    }
}
