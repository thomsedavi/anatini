using System.Security.Claims;
using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Context.Extensions
{
    public static class ContextExtensions
    {
        public static async Task<Account?> GetAccountAsync(this ApplicationDbContext context, string normalizedEmail)
        {
            return await context.Users.FirstOrDefaultAsync(user => user.Emails.Any(userEmail => userEmail.NormalizedEmail.Equals(normalizedEmail)));
        }

        public static async Task<bool> IsTrusted(this ApplicationDbContext context, ClaimsPrincipal account)
        {
            if (account.HasClaim(claim => claim.Type == "http://anatini.com/claims/istrusted" && claim.Value == "true"))
            {
                return true;
            }
            else
            {
                var accountIdString = account.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(accountIdString) || !Guid.TryParse(accountIdString, out Guid accountId))
                {
                    return false;
                }
                else
                {
                    bool hasReceivedTrust = await context.AccountProfileRelationships
                        .Where(trustedRelationship => trustedRelationship.Label == AccountProfileRelationshipLabel.IsTrusted && trustedRelationship.TargetProfile.AccountRelationships.Any(ownedRelationship => ownedRelationship.SourceAccountId == accountId && ownedRelationship.Label == AccountProfileRelationshipLabel.IsOwned))
                        .GroupBy(accountProfileTrust => accountProfileTrust.TargetProfileId)
                        .AnyAsync(profileTrustGroup => profileTrustGroup.Count() >= 2);

                    if (hasReceivedTrust)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
    }
}
