using System.Net.Mime;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Context.Entities.Extensions;
using Anatini.Server.Context.Extensions;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Profiles.Extensions;
using Anatini.Server.Results;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Anatini.Server.Authentication
{
    [ApiController]
    [Route("api/authentication")]
    public class AuthenticationController(ApplicationDbContext context, UserManager<Account> accountManager, SignInManager<Account> signInManager, IBlobService blobService, IAntiforgery antiforgery) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpGet("csrf-token")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult GetCsrfToken()
        {
            var tokens = antiforgery.GetAndStoreTokens(HttpContext);

            if (!string.IsNullOrWhiteSpace(tokens.RequestToken))
            {
                Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken, new CookieOptions
                {
                    HttpOnly = false,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Path = "/"
                });
            }

            return NoContent();
        }

        [HttpPost("email")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostEmail([FromForm] EmailForm emailForm)
        {
            try
            {
                Context.AddAccountEmail(emailForm.Email, NormalizeEmail(emailForm.Email));
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException dbUpdateException) when (dbUpdateException.InnerException is PostgresException postgresException && postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                // do not confirm that an account with this email already exists
                return NoContent();
            }

            return NoContent();
        }

        [HttpPost("sign-up")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostSignUp([FromForm] SignUpForm signUpForm)
        {
            var accountEmail = await Context.AccountEmails.FirstOrDefaultAsync(accountEmail => accountEmail.NormalizedEmail.Equals(NormalizeEmail(signUpForm.Email)));

            if (accountEmail == null || accountEmail.EmailConfirmed)
            {
                return NotFound();
            }

            if (accountEmail.ConfirmationCode != signUpForm.ConfirmationCode)
            {
                Context.AccountEmails.Remove(accountEmail);
                await Context.SaveChangesAsync();
                return NotFound();
            }

            await using var transaction = await Context.Database.BeginTransactionAsync();

            try
            {
                var (identityResult, account) = await AccountManager.AddAccountAsync(signUpForm.Password, accountEmail);

                if (!identityResult.Succeeded)
                {
                    // TODO log errors
                    await transaction.RollbackAsync();
                    return Problem();
                }

                Context.AddUser(account.Id, signUpForm.Name, signUpForm.Visibility, NormalizeHandleOrNull(signUpForm.Handle));

                await Context.SaveChangesAsync();

                await transaction.CommitAsync();

                await signInManager.SignInAsync(account, isPersistent: signUpForm.IsPersistent ?? false);

                return Ok(await GetAccountResponse());
            }
            catch
            {
                // TODO log errors
                await transaction.RollbackAsync();
                throw;
            }
        }

        [Authorize]
        [HttpPost("sign-out")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> PostSignOut()
        {
            await signInManager.SignOutAsync();

            // TODO
            //return RedirectToAction("", "");
            return NoContent();
        }

        // TODO when changing password call AccountManager.UpdateSecurityStampAsync(account)

        [HttpPost("sign-in")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostSignIn([FromForm] SignInForm signInForm)
        {
            var account = await Context.GetAccountAsync(NormalizeEmail(signInForm.Email));

            if (account == null)
            {
                return Unauthorized();
            }

            var signInResult = await signInManager.PasswordSignInAsync(account, signInForm.Password, signInForm.IsPersistent ?? false, lockoutOnFailure: true);

            if (!signInResult.Succeeded)
            {
                return Unauthorized();
            }

            return Ok(await GetAccountResponse());
        }

        [Authorize]
        [HttpPost("email/verify")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        [Produces(MediaTypeNames.Application.Json)]
        public IActionResult PostVerifyEmail([FromForm] VerifyEmailForm verifyEmailForm)
        {
            return Problem();
        }

        [HttpGet("is-authenticated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetIsAuthenticated()
        {
            return Ok(await GetAccountResponse());
        }

        [NonAction]
        private async Task<AuthenticationResult> GetAccountResponse()
        {
            var response = new AuthenticationResult
            {
                IsAuthenticated = false
            };

            if (TryGetRequesterAccountId(out Guid requesterAccountId))
            {
                var account = await Context.Accounts.FirstOrDefaultAsync(account => account.Id == requesterAccountId);

                if (account != null)
                {
                    response.IsAuthenticated = true;
                    response.IsTrusted = await Context.IsTrusted(ClaimsPrincipal);
                    response.AccountId = account.Id;

                    var profilesQueryable = Context.Profiles.AsQueryable();

                    if (TryGetRequesterProfileId(out Guid requesterProfileId))
                    {
                        profilesQueryable = profilesQueryable
                            .Where(profile => profile.Id == requesterProfileId);
                    }
                    else
                    {
                        profilesQueryable = profilesQueryable
                            .Where(profile => profile.Type == ProfileType.User && profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned));
                    }

                    var activeProfile = await profilesQueryable
                            .Select(ProfileSummaryDto.ProjectionWithRelationships)
                            .FirstAsync();

                    response.ActiveProfile = await activeProfile.ToProfileSummaryResultAsync();

                    var profiles = await Context.Profiles
                        .Where(profile => profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned))
                        .Select(ProfileSummaryDto.ProjectionWithRelationships)
                        .ToListAsync();

                    if (profiles.Count != 0)
                    {
                        response.Profiles = await Task.WhenAll(profiles.Select(profile => profile.ToProfileSummaryResultAsync()));
                    }
                }
            }

            return response;
        }
    }
}
