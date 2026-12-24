using Anatini.Server.Dtos.Users;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Spaces.Extensions;

namespace Anatini.Server.Users.Extensions
{
    public static class UserExtensions
    {
        public static async Task<UserResult> ToUserResultAsync(this UserDto user, IBlobService? blobService = null)
        {
            var userResult = new UserResult
            {
                Id = user.Id,
                Handle = user.Handle,
                Name = user.Name,
                About = user.About,
                Visibility = user.Visibility.ToString(),
                Spaces = user.SpaceRelationships.Select(userSpaceRelationship => userSpaceRelationship.TargetSpace.ToSpaceSummaryResult()),
                IconImage = await user.GetIconImageResultAsync(blobService),
                IsTrusted = user.ReceivedUserRelationships?.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsTrusted),
                IsFollowed = user.ReceivedUserRelationships?.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed),
                IsHidden = user.ReceivedUserRelationships?.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsHidden)
            };

            return userResult;
        }

        private static async Task<ImageResult?> GetIconImageResultAsync(this UserDto user, IBlobService? blobService = null)
        {
            ImageResult? iconImage = null;

            if (user.IconImage != null && blobService != null)
            {
                iconImage = new ImageResult
                {
                    Uri = await blobService.GenerateUserImageLink(user.IconImage.BlobContainerName, user.IconImage.BlobName),
                    AltText = user.IconImage.AltText,
                };
            }

            return iconImage;
        }

        public static async Task<OwnerSummaryResult> ToOwnerSummaryResultAsync(this UserSummaryDto user, IBlobService? blobService = null)
        {
            return new OwnerSummaryResult
            {
                Id = user.Id,
                Type = OwnerType.User.ToString(),
                Name = user.Name,
                Handle = user.Handle,
                Visibility = user.Visibility.ToString(),
                IconImage = await user.GetIconImageResultAsync(blobService),
                IsFollowed = user.ReceivedUserRelationships?.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed),
                IsHidden = user.ReceivedUserRelationships?.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsHidden)
            };
        }

        private static async Task<ImageResult?> GetIconImageResultAsync(this UserSummaryDto user, IBlobService? blobService = null)
        {
            ImageResult? iconImage = null;

            if (user.IconImage != null && blobService != null)
            {
                iconImage = new ImageResult
                {
                    Uri = await blobService.GenerateUserImageLink(user.IconImage.BlobContainerName, user.IconImage.BlobName),
                    AltText = user.IconImage.AltText,
                };
            }

            return iconImage;
        }
    }
}
