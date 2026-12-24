using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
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
                Handle = space.Handle,
                Name = space.Name,
                About = space.About,
                Visibility = space.Visibility.ToString(),
                IconImage = await space.GetIconImageResultAsync(blobService),
                IsEditable = isAuthenticated ? space.UserRelationships.Any(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned) : null,
                Settings = space.Settings.ToDictionary(setting => setting.Key, setting => setting.Value)
            };
        }

        private static async Task<ImageResult?> GetIconImageResultAsync(this Space space, IBlobService? blobService = null)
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

        public static SpaceSummaryResult ToSpaceSummaryResult(this SpaceSummaryDto space)
        {
            return new SpaceSummaryResult
            {
                Id = space.Id,
                Handle = space.Handle,
                Name = space.Name,
                Visibility = space.Visibility.ToString()
            };
        }

        public static async Task<OwnerSummaryResult> ToOwnerSummaryResultAsync(this SpaceSummaryDto space, IBlobService? blobService = null)
        {
            return new OwnerSummaryResult
            {
                Id = space.Id,
                Type = OwnerType.Space.ToString(),
                Handle = space.Handle,
                Name = space.Name,
                Visibility = space.Visibility.ToString(),
                IconImage = await space.GetIconImageResultAsync(blobService),
                IsFollowed = space.UserRelationships?.Any(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsFollowed),
                IsHidden = space.UserRelationships?.Any(userSpaceRelationship => userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsHidden)
            };
        }

        private static async Task<ImageResult?> GetIconImageResultAsync(this SpaceSummaryDto space, IBlobService? blobService = null)
        {
            ImageResult? iconImage = null;

            if (space.IconImage != null && blobService != null)
            {
                iconImage = new ImageResult
                {
                    Uri = await blobService.GenerateUserImageLink(space.IconImage.BlobContainerName, space.IconImage.BlobName),
                    AltText = space.IconImage.AltText,
                };
            }

            return iconImage;
        }
    }
}
