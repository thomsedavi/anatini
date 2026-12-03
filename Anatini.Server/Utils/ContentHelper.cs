using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Spaces.Extensions;
using Anatini.Server.Users.Extensions;

namespace Anatini.Server.Utils
{
    public static class ContentHelper
    {
        public static async Task<(bool? isBookmarked, bool? isHidden, bool? isLiked, bool? isCollected, bool? isOwned, OwnerHeaderResult? ownerHeader)> GetUserContentDetails(Content content, Guid? userId, ApplicationUser? contentUser, Space? contentSpace, IBlobService? blobService = null)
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

            OwnerHeaderResult? ownerHeader = null;

            if (contentUser != null)
            {
                ownerHeader = await contentUser.ToOwnerHeaderResultAsync(userId.HasValue, blobService);
            }
            else if (contentSpace != null)
            {
                ownerHeader = await contentSpace.ToOwnerHeaderResultAsync(userId.HasValue, blobService);
            }

            return (isBookmarked, isHidden, isLiked, isCollected, isOwned, ownerHeader);
        }
    }
}
