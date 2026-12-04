using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Spaces.Extensions;
using Anatini.Server.Users.Extensions;

namespace Anatini.Server.Utils
{
    public static class ContentHelper
    {
        public static async Task<(bool? isBookmarked, bool? isHidden, bool? isLiked, bool? isCollected, bool? isOwned, OwnerSummaryResult? ownerSummary)> GetUserContentDetails(ContentDto content, Guid? userId, UserSummaryDto? contentUser, SpaceSummaryDto? contentSpace, IBlobService? blobService = null)
        {
            bool? isBookmarked = null;
            bool? isHidden = null;
            bool? isLiked = null;
            bool? isCollected = null;
            bool? isOwned = null;

            if (userId.HasValue)
            {
                isBookmarked = content.UserRelationships?.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsBookmarked);
                isHidden = content.UserRelationships?.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsHidden);
                isLiked = content.UserRelationships?.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsLiked);
                isCollected = content.UserRelationships?.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsCollected);

                if (contentUser?.Id == userId.Value)
                {
                    isOwned = true;
                }
                else if (contentSpace?.UserRelationships?.Any(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned) ?? false)
                {
                    isOwned = true;
                }
                else
                {
                    isOwned = false;
                }
            }

            OwnerSummaryResult? ownerSummary = null;

            if (contentUser != null)
            {
                ownerSummary = await contentUser.ToOwnerSummaryResultAsync(blobService);
            }
            else if (contentSpace != null)
            {
                ownerSummary = await contentSpace.ToOwnerSummaryAsync(blobService);
            }

            return (isBookmarked, isHidden, isLiked, isCollected, isOwned, ownerSummary);
        }

        [Obsolete("Retrieve entity as DTO before converting to result")]
        public static async Task<(bool? isBookmarked, bool? isHidden, bool? isLiked, bool? isCollected, bool? isOwned, OwnerSummaryResult? ownerSummary)> GetUserContentDetails(Content content, Guid? userId, ApplicationUser? contentUser, Space? contentSpace, IBlobService? blobService = null)
        {
            bool? isBookmarked = null;
            bool? isHidden = null;
            bool? isLiked = null;
            bool? isCollected = null;
            bool? isOwned = null;

            if (userId.HasValue)
            {
                isBookmarked = content.UserRelationships.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsBookmarked);
                isHidden = content.UserRelationships.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsHidden);
                isLiked = content.UserRelationships.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsLiked);
                isCollected = content.UserRelationships.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsCollected);

                if (contentUser?.Id == userId.Value)
                {
                    isOwned = true;
                }
                else if (contentSpace?.UserRelationships.Any(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned) ?? false)
                {
                    isOwned = true;
                }
                else
                {
                    isOwned = false;
                }
            }

            OwnerSummaryResult? ownerSummary = null;

            if (contentUser != null)
            {
                ownerSummary = await contentUser.ToOwnerSummaryResultAsync(userId.HasValue, blobService);
            }
            else if (contentSpace != null)
            {
                ownerSummary = await contentSpace.ToOwnerSummaryResultAsync(userId.HasValue, blobService);
            }

            return (isBookmarked, isHidden, isLiked, isCollected, isOwned, ownerSummary);
        }
    }
}
