using System.Security.Claims;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Authorization
{
    public sealed class WriteProfileRequirement : IAuthorizationRequirement { }

    public sealed class WriteProfileHandler(ApplicationDbContext dbContext) : AuthorizationHandler<WriteProfileRequirement, Profile>
    {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, WriteProfileRequirement requirement, Profile profile)
        {
            var accountIdString = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(accountIdString) || !Guid.TryParse(accountIdString, out Guid accountId))
            {
                context.Fail();
                return;
            };

            var isOwned = await dbContext.AccountProfileRelationships
                .AnyAsync(accountProfileRelationship => accountProfileRelationship.SourceAccountId == accountId && accountProfileRelationship.TargetProfileId == profile.Id && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);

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
