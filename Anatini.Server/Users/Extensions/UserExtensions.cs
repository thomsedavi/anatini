using Anatini.Server.Context.Entities;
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

        public static async Task<OwnerHeaderResult> ToOwnerHeaderResultAsync(this ApplicationUser user, bool isAuthenticated, IBlobService? blobService = null)
        {
            return new OwnerHeaderResult
            {
                Id = user.Id,
                Type = OwnerType.User.ToString(),
                Name = user.Name,
                Handle = user.Handle,
                IconImage = await user.GetIconImageResultAsync(blobService),
                IsFollowed = isAuthenticated ? user.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed) : null
            };
        }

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
