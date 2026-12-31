using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;

namespace Anatini.Server.Profiles.Extensions
{
    public static class ProfileExtensions
    {
        public static async Task<ProfileSummaryResult> ToProfileSummaryResultAsync(this ProfileSummaryDto profile, IBlobService? blobService = null)
        {
            var profileSummaryResult = new ProfileSummaryResult
            {
                Id = profile.Id,
                Type = profile.Type.ToString(),
                Handle = profile.Handle,
                Name = profile.Name,
                Visibility = profile.Visibility.ToString(),
                IsTrusted = profile.IsTrusted,
                IconImage = await profile.GetIconImageResultAsync(blobService)
            };

            if (profile.ReceivedProfileRelationships != null)
            {
                profileSummaryResult.IsFollowed = profile.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsFollowed);
                profileSummaryResult.IsHidden = profile.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsHidden);
            }

            return profileSummaryResult;
        }

        public static async Task<ImageResult?> GetIconImageResultAsync(this ProfileDto profile, IBlobService? blobService = null)
        {
            ImageResult? iconImage = null;

            if (profile.IconImage != null && blobService != null)
            {
                iconImage = new ImageResult
                {
                    Uri = await blobService.GenerateProfileImageLink(profile.IconImage.BlobContainerName, profile.IconImage.BlobName),
                    AltText = profile.IconImage.AltText,
                };
            }

            return iconImage;
        }

        private static async Task<ImageResult?> GetIconImageResultAsync(this ProfileSummaryDto profile, IBlobService? blobService = null)
        {
            ImageResult? iconImage = null;

            if (profile.IconImage != null && blobService != null)
            {
                iconImage = new ImageResult
                {
                    Uri = await blobService.GenerateProfileImageLink(profile.IconImage.BlobContainerName, profile.IconImage.BlobName),
                    AltText = profile.IconImage.AltText,
                };
            }

            return iconImage;
        }
    }
}
