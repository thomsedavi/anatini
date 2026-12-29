using Anatini.Server.Dtos.Content;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Profiles.Extensions;
using Anatini.Server.Results;

namespace Anatini.Server.Utils
{
    public static class ContentHelper
    {
        public static async Task<(bool? isBookmarked, bool? isHidden, bool? isLiked, bool? isCollected, bool? isEditable, ProfileSummaryResult? profileSummary)> GetContentDetails(ContentDto content, ProfileSummaryDto? contentProfileSummary, IBlobService? blobService = null)
        {
            ProfileSummaryResult? profileSummaryResult = null;
            bool? isEditable = null;
            bool? isBookmarked = null;
            bool? isHidden = null;
            bool? isLiked = null;
            bool? isCollected = null;

            if (contentProfileSummary != null)
            {
                profileSummaryResult = await contentProfileSummary.ToProfileSummaryResultAsync(blobService);

                if (contentProfileSummary.AccountRelationships != null)
                {
                    isEditable = contentProfileSummary.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);
                }
            }

            if (content.AccountRelationships != null)
            {
                isBookmarked = content.AccountRelationships.Any(accountContentRelationship => accountContentRelationship.Label == AccountContentRelationshipLabel.IsBookmarked);
                isHidden = content.AccountRelationships.Any(accountContentRelationship => accountContentRelationship.Label == AccountContentRelationshipLabel.IsHidden);
                isLiked = content.AccountRelationships.Any(accountContentRelationship => accountContentRelationship.Label == AccountContentRelationshipLabel.IsLiked);
                isCollected = content.AccountRelationships.Any(accountContentRelationship => accountContentRelationship.Label == AccountContentRelationshipLabel.IsCollected);
            }

            return (isBookmarked, isHidden, isLiked, isCollected, isEditable, profileSummaryResult);
        }
    }
}
