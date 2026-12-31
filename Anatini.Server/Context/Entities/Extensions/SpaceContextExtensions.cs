using Anatini.Server.Enums;

namespace Anatini.Server.Context.Entities.Extensions
{
    public static class SpaceContextExtensions
    {
        public static Space AddSpace(this ApplicationDbContext context, Guid accountId, string name, Visibility visibility, string? handle = null)
        {
            var spaceId = Guid.CreateVersion7();
            var utcNow = DateTime.UtcNow;

            var spaceHandle = new ProfileHandle
            {
                Id = Guid.CreateVersion7(),
                ProfileId = spaceId,
                Type = ProfileType.Space,
                Handle = handle ?? spaceId.ToString(),
                CreatedAtUtc = utcNow
            };

            var accountSpaceRelationship = new AccountProfileRelationship
            {
                SourceAccountId = accountId,
                TargetProfileId = spaceId,
                Label = AccountProfileRelationshipLabel.IsOwned,
                CreatedAtUtc = utcNow
            };

            var space = new Space
            {
                Id = spaceId,
                Type = ProfileType.Space,
                Name = name,
                Handle = handle ?? spaceId.ToString(),
                Visibility = visibility,
                Handles = [spaceHandle],
                ReceivedAccountRelationships = [accountSpaceRelationship],
                CreatedAtUtc = utcNow,
                UpdatedAtUtc = utcNow
            };

            context.Add(space);

            return space;
        }
    }
}
