using Anatini.Server.Dtos.Spaces;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Profiles.Extensions;
using Anatini.Server.Results;

namespace Anatini.Server.Spaces
{
    public static class SpaceExtensions
    {
        public static async Task<SpaceResult> ToSpaceResultAsync(this SpaceDto space, IBlobService? blobService = null)
        {
            var spaceResult = new SpaceResult
            {
                Id = space.Id,
                Handle = space.Handle,
                Name = space.Name,
                About = space.About,
                Visibility = space.Visibility.ToString(),
                IconImage = await space.GetIconImageResultAsync(blobService),
                Settings = space.Settings.ToDictionary(setting => setting.Key, setting => setting.Value)
            };

            if (space.AccountRelationships != null)
            {
                spaceResult.IsFollowed = space.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsFollowed);
                spaceResult.IsHidden = space.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsHidden);
                spaceResult.IsEditable = space.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);
            }

            return spaceResult;
        }
    }
}
