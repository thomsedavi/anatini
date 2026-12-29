using System.Security.Claims;
using Anatini.Server.Context;
using Anatini.Server.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Authorization
{
    public sealed class WriteProfileRequirement : IAuthorizationRequirement { }

    public sealed class WriteProfileHandler(ApplicationDbContext dbContext) : AuthorizationHandler<WriteProfileRequirement, Guid>
    {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, WriteProfileRequirement requirement, Guid profileId)
        {
            var accountIdString = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(accountIdString) || !Guid.TryParse(accountIdString, out Guid accountId))
            {
                context.Fail();
                return;
            };

            var isOwned = await dbContext.AccountProfileRelationships
                .AnyAsync(accountProfileRelationship => accountProfileRelationship.SourceAccountId == accountId && accountProfileRelationship.TargetProfileId == profileId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);

            if (isOwned)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }

            return;
        }
    }
}
