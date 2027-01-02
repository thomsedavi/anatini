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

                if (contentProfileSummary.ReceivedAccountRelationships != null)
                {
                    isEditable = contentProfileSummary.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);
                }
            }

            if (content.ReceivedProfileRelationships != null)
            {
                isBookmarked = content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.Label == ProfileContentRelationshipLabel.IsBookmarked);
                isHidden = content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.Label == ProfileContentRelationshipLabel.IsHidden);
                isLiked = content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.Label == ProfileContentRelationshipLabel.IsLiked);
                isCollected = content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.Label == ProfileContentRelationshipLabel.IsCollected);
            }

            return (isBookmarked, isHidden, isLiked, isCollected, isEditable, profileSummaryResult);
        }
    }
}
