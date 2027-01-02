using Anatini.Server.Dtos.Users;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Profiles.Extensions;
using Anatini.Server.Results;

namespace Anatini.Server.Users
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
                IconImage = await user.GetIconImageResultAsync(blobService),
                Settings = user.Settings.ToDictionary(setting => setting.Key, setting => setting.Value)
            };

            if (user.ReceivedAccountRelationships != null)
            {
                userResult.IsEditable = user.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);
            }

            if (user.ReceivedProfileRelationships != null)
            {
                userResult.IsTrusted = user.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsTrusted);
                userResult.IsFollowed = user.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsFollowed);
                userResult.IsHidden = user.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsHidden);
            }

            return userResult;
        }
    }
}
