using System.Security.Claims;
using Anatini.Server.Context.Entities;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Context.Extensions
{
    public static class ContextExtensions
    {
        public static async Task<Account?> GetAccountAsync(this ApplicationDbContext context, string normalizedEmail)
        {
            return await context.Users.FirstOrDefaultAsync(user => user.Emails.Any(userEmail => userEmail.NormalizedEmail.Equals(normalizedEmail)));
        }

        public static async Task<bool> IsTrusted(this ApplicationDbContext context, ClaimsPrincipal claimsPrinicipal)
        {
            if (claimsPrinicipal.HasClaim(claim => claim.Type == "http://anatini.com/claims/istrusted" && claim.Value == "true"))
            {
                return true;
            }

            var accountIdString = claimsPrinicipal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(accountIdString) || !Guid.TryParse(accountIdString, out Guid accountId))
            {
                return false;
            }

            var isTrusted = await context.UserClaims.AnyAsync(accountClaim => accountClaim.UserId == accountId && accountClaim.ClaimType == "http://anatini.com/claims/istrusted" && accountClaim.ClaimValue == "true");

            if (isTrusted)
            {
                return true;
            }

            return false;
        }
    }
}
