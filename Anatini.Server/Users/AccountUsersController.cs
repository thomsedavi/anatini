using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Anatini.Server.Users
{
    [ApiController]
    [Route("api/users/{userHandle}")]
    public class AccountUsersController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [Authorize(Policy = "IsTrusted")]
        [HttpPost("trust")]
        public async Task<IActionResult> PostUserTrust(string userHandle) => await UsingUserDtoAsync(userHandle, async (user) =>
        {
            return await AddUserUserRelationship(Context, user.Id, ProfileProfileRelationshipLabel.IsTrusted);
        });

        [Authorize(Policy = "IsTrusted")]
        [HttpDelete("trust")]
        public async Task<IActionResult> DeleteUserTrust(string userHandle) => await UsingUserDtoAsync(userHandle, async (user) =>
        {
            return await DeleteUserUserRelationship(Context, user.Id, ProfileProfileRelationshipLabel.IsTrusted);
        });

        [HttpPost("follow")]
        public async Task<IActionResult> PostUserFollow(string userHandle) => await UsingUserDtoAsync(userHandle, async (user) =>
        {
            return await AddUserUserRelationship(Context, user.Id, ProfileProfileRelationshipLabel.IsFollowed);
        }, new ContextSettings { IncludeRelationships = false });

        [HttpDelete("follow")]
        public async Task<IActionResult> DeleteUserFollow(string userHandle) => await UsingUserDtoAsync(userHandle, async (user) =>
        {
            return await DeleteUserUserRelationship(Context, user.Id, ProfileProfileRelationshipLabel.IsFollowed);
        });

        [HttpPost("hide")]
        public async Task<IActionResult> PostUserHide(string userHandle) => await UsingUserDtoAsync(userHandle, async (user) =>
        {
            return await AddUserUserRelationship(Context, user.Id, ProfileProfileRelationshipLabel.IsHidden);
        }, new ContextSettings { IncludeRelationships = false });

        [HttpDelete("hide")]
        public async Task<IActionResult> DeleteUserHide(string userHandle) => await UsingUserDtoAsync(userHandle, async (user) =>
        {
            return await DeleteUserUserRelationship(Context, user.Id, ProfileProfileRelationshipLabel.IsHidden);
        });

        private async Task<IActionResult> AddUserUserRelationship(ApplicationDbContext context, Guid targetUserId, AccountProfileRelationshipLabel label)
        {
            if (TryGetRequesterAccountId(out Guid requesterAccountId))
            {
                if (label == AccountProfileRelationshipLabel.IsTrusted && await context.AccountProfileRelationships.AnyAsync(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.TargetProfileId == targetUserId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned))
                {
                    return BadRequest();
                }

                var accountProfileRelationship = new AccountProfileRelationship
                {
                    SourceAccountId = requesterAccountId,
                    TargetProfileId = targetUserId,
                    Label = label,
                    CreatedAtUtc = DateTime.UtcNow
                };

                context.Add(accountProfileRelationship);

                try
                {
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException dbUpdateException) when (dbUpdateException.InnerException is PostgresException postgresException && postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
                {
                }

                return Created();
            }
            else
            {
                return Problem();
            }
        }

        private async Task<IActionResult> DeleteUserUserRelationship(ApplicationDbContext context, Guid targetUserId, AccountProfileRelationshipLabel label)
        {
            if (TryGetRequesterAccountId(out Guid requesterAccountId))
            {
                if (label == AccountProfileRelationshipLabel.IsTrusted && await context.AccountProfileRelationships.AnyAsync(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.TargetProfileId == targetUserId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned))
                {
                    return BadRequest();
                }

                var accountProfileRelationship = await context.AccountProfileRelationships.FirstOrDefaultAsync(accountProfileRelationship => accountProfileRelationship.TargetProfileId == targetUserId && accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == label);

                if (accountProfileRelationship != null)
                {
                    context.Remove(accountProfileRelationship);
                    await context.SaveChangesAsync();
                }

                return NoContent();
            }
            else
            {
                return Problem();
            }
        }
    }
}
