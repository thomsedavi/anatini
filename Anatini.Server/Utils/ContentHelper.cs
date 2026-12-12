using Anatini.Server.Dtos;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Spaces.Extensions;
using Anatini.Server.Users.Extensions;

namespace Anatini.Server.Utils
{
    public static class ContentHelper
    {
        public static async Task<(bool? isBookmarked, bool? isHidden, bool? isLiked, bool? isCollected, bool? isEditable, OwnerSummaryResult? ownerSummary)> GetUserContentDetails(ContentDto content, Guid? userId, UserSummaryDto? contentUser, SpaceSummaryDto? contentSpace, IBlobService? blobService = null)
        {
            bool? isBookmarked = null;
            bool? isHidden = null;
            bool? isLiked = null;
            bool? isCollected = null;
            bool? isEditable = null;

            if (userId.HasValue)
            {
                isBookmarked = content.UserRelationships?.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsBookmarked);
                isHidden = content.UserRelationships?.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsHidden);
                isLiked = content.UserRelationships?.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsLiked);
                isCollected = content.UserRelationships?.Any(userContentRelationship => userContentRelationship.Label == UserContentRelationshipLabel.IsCollected);

                if (contentUser?.Id == userId.Value)
                {
                    isEditable = true;
                }
                else if (contentSpace?.UserRelationships?.Any(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned) ?? false)
                {
                    isEditable = true;
                }
                else
                {
                    isEditable = false;
                }
            }

            OwnerSummaryResult? ownerSummary = null;

            if (contentUser != null)
            {
                ownerSummary = await contentUser.ToOwnerSummaryResultAsync(blobService);
            }
            else if (contentSpace != null)
            {
                ownerSummary = await contentSpace.ToOwnerSummaryResultAsync(blobService);
            }

            return (isBookmarked, isHidden, isLiked, isCollected, isEditable, ownerSummary);
        }
    }
}
