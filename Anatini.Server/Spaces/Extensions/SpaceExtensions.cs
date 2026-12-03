using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;

namespace Anatini.Server.Spaces.Extensions
{
    public static class SpaceExtensions
    {
        public static async Task<SpaceResult> ToSpaceResultAsync(this Space space, bool isAuthenticated, IBlobService? blobService = null)
        {
            return new SpaceResult
            {
                Id = space.Id,
                Name = space.Name,
                About = space.About,
                Handle = space.Handle,
                Visibility = space.Visibility.ToString(),
                IconImage = await space.GetIconImageAsync(blobService),
                IsOwned = isAuthenticated ? space.UserRelationships.Any(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned) : null,
                Settings = space.Settings.ToDictionary(setting => setting.Key, setting => setting.Value)
            };
        }

        public static async Task<OwnerHeaderResult> ToOwnerHeaderResultAsync(this Space space, bool isAuthenticated, IBlobService? blobService = null)
        {
            return new OwnerHeaderResult
            {
                Id = space.Id,
                Type = OwnerType.Space.ToString(),
                Name = space.Name,
                Handle = space.Handle,
                IconImage = await space.GetIconImageAsync(blobService),
                IsFollowed = isAuthenticated ? space.UserRelationships.Any(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsFollowed) : null
            };
        }

        private static async Task<ImageResult?> GetIconImageAsync(this Space space, IBlobService? blobService = null)
        {
            ImageResult? iconImage = null;

            if (blobService != null)
            {
                var userIconImage = space.Images.FirstOrDefault(image => image.Handle == "icon");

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
