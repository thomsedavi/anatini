using Anatini.Server.Contents;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Dtos.Works;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Utils;

namespace Anatini.Server.Works
{
    public static class WorkExtensions
    {
        public static async Task<WorkResult> ToWorkResultAsync(this WorkDto work, IBlobService? blobService = null, ProfileSummaryDto? workProfileSummary = null)
        {
            if (work is WorkWithProfileDto workWithProfile)
            {
                workProfileSummary ??= workWithProfile.Profile;
            }

            var (isBookmarked, isHidden, isLiked, isCollected, isEditable, profileSummary) = await ContentHelper.GetContentDetails(work, workProfileSummary, blobService);

            return new WorkResult
            {
                Id = work.Id,
                Profile = profileSummary,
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

        public static IQueryable<Work> ApplyFilters(this IQueryable<Work> worksQueryable, Guid? requesterAccountId = null, WorksQuery? worksQuery = null, Guid? worksProfileId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (requesterAccountId.HasValue)
            {
                worksQueryable = worksQueryable
                    .Where(work => (work.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (worksQuery != null)
                {
                    worksQueryable = worksQueryable
                        .ApplyContentsFilters(requesterAccountId.Value, worksQuery, worksProfileId);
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
