using Anatini.Server.Enums;

namespace Anatini.Server.Context.Entities.Extensions
{
    public static class UserContextExtensions
    {
        public static User AddUser(this ApplicationDbContext context, Guid accountId, string name, Visibility visibility, string? handle = null)
        {
            var userId = Guid.CreateVersion7();
            var utcNow = DateTime.UtcNow;

            var userHandle = new ProfileHandle
            {
                Id = Guid.CreateVersion7(),
                ProfileId = userId,
                Type = ProfileType.User,
                Handle = handle ?? userId.ToString(),
                CreatedAtUtc = utcNow
            };

            var accountUserIsOwnedRelationship = new AccountProfileRelationship
            {
                SourceAccountId = accountId,
                TargetProfileId = userId,
                Label = AccountProfileRelationshipLabel.IsOwned,
                CreatedAtUtc = utcNow
            };

            var user = new User
            {
                Id = userId,
                Type = ProfileType.User,
                Name = name,
                Handle = handle ?? userId.ToString(),
                Visibility = visibility,
                Handles = [userHandle],
                ReceivedAccountRelationships = [accountUserIsOwnedRelationship],
                CreatedAtUtc = utcNow,
                UpdatedAtUtc = utcNow
            };

            context.Add(user);

            return user;
        }
    }
}
