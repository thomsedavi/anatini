using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Users
{
    public class UserDto : ProfileDto, IProjectable<User, UserDto>
    {
        public static Expression<Func<User, UserDto>> Projection =>
            user => new UserDto
            {
                Id = user.Id,
                Handle = user.Handle,
                Name = user.Name,
                About = user.About,
                Visibility = user.Visibility,
                IconImage = user.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault(),
                Settings = user.Settings
                    .Select(setting => new ProfileSettingDto
                    {
                        Key = setting.Key,
                        Value = setting.Value
                    })
                    .ToList()
            };

        public static Expression<Func<User, UserDto>> ProjectionWithRelationships(Guid sourceAccountId, Guid sourceProfileId) =>
            user => new UserDto
            {
                Id = user.Id,
                Handle = user.Handle,
                Name = user.Name,
                About = user.About,
                Visibility = user.Visibility,
                IconImage = user.Images
                    .Where(image => image.Handle == "icon")
                    .Select(image => new ImageDto
                    {
                        BlobName = image.BlobName,
                        BlobContainerName = image.BlobContainerName,
                        AltText = image.AltText
                    })
                    .FirstOrDefault(),
                Settings = user.Settings
                    .Select(setting => new ProfileSettingDto
                    {
                        Key = setting.Key,
                        Value = setting.Value
                    })
                    .ToList(),
                ReceivedAccountRelationships = user.ReceivedAccountRelationships
                    .Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == sourceAccountId)
                    .Select(accountProfileRelationship => new AccountProfileRelationshipSummaryDto
                    {
                        Label = accountProfileRelationship.Label
                    })
                    .ToList(),
                ReceivedProfileRelationships = user.ReceivedProfileRelationships
                    .Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == sourceProfileId)
                    .Select(profileProfileRelationship => new ProfileProfileRelationshipSummaryDto
                    {
                        Label = profileProfileRelationship.Label
                    })
                    .ToList()
            };
    }
}
