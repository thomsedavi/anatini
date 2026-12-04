using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Spaces.Extensions;

namespace Anatini.Server.Users.Extensions
{
    public static class UserExtensions
    {
        public static async Task<UserResult> ToUserResultAsync(this ApplicationUser user, bool isAuthenticated, IBlobService? blobService = null)
        {
            var userResult = new UserResult
            {
                Id = user.Id,
                Name = user.Name,
                Handle = user.Handle,
                About = user.About,
                Visibility = user.Visibility.ToString(),
                Spaces = await Task.WhenAll(user.SpaceRelationships.Select(userSpaceRelationship => userSpaceRelationship.TargetSpace.ToSpaceResultAsync(isAuthenticated, blobService))),
                IconImage = await user.GetIconImageResultAsync(blobService),
                IsTrusted = isAuthenticated ? user.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsTrusted) : null,
                IsFollowed = isAuthenticated ? user.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed) : null
            };

            return userResult;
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
                IsFollowed = user.ReceivedUserRelationships?.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed)
            };
        }

        [Obsolete("Retrieve entity as DTO before converting to result")]
        public static async Task<OwnerSummaryResult> ToOwnerSummaryResultAsync(this ApplicationUser user, bool isAuthenticated, IBlobService? blobService = null)
        {
            return new OwnerSummaryResult
            {
                Id = user.Id,
                Type = OwnerType.User.ToString(),
                Name = user.Name,
                Handle = user.Handle,
                Visibility = user.Visibility.ToString(),
                IconImage = await user.GetIconImageResultAsync(blobService),
                IsFollowed = isAuthenticated ? user.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed) : null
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

        [Obsolete("Retrieve entity as DTO before converting to result")]
        private static async Task<ImageResult?> GetIconImageResultAsync(this ApplicationUser user, IBlobService? blobService = null)
        {
            ImageResult? iconImage = null;

            if (blobService != null)
            {
                var userIconImage = user.Images.FirstOrDefault(image => image.Handle == "icon");

                if (userIconImage != null)
                {
                    iconImage = new ImageResult
                    {
                        Uri = await blobService.GenerateUserImageLink(userIconImage.BlobContainerName, userIconImage.BlobName),
                        AltText = userIconImage.AltText,
                    };
                }
            }

            return iconImage;
        }
    }
}
