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

            if (space.ReceivedAccountRelationships != null)
            {
                spaceResult.IsEditable = space.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);
            }

            if (space.ReceivedProfileRelationships != null)
            {
                spaceResult.IsFollowed = space.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsFollowed);
                spaceResult.IsHidden = space.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsHidden);
            }

            return spaceResult;
        }
    }
}
