using System.Net.Mime;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Context.Entities.Extensions;
using Anatini.Server.Context.Extensions;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Spaces.Extensions;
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
    public class AuthenticationController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IBlobService blobService, IAntiforgery antiforgery) : AnatiniControllerBase(context, userManager, blobService)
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
                Context.AddUserEmail(emailForm.Email, NormalizeEmail(emailForm.Email));
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException dbUpdateException) when (dbUpdateException.InnerException is PostgresException postgresException && postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                // do not confirm that a user with this email already exists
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
            var userEmail = await Context.UserEmails.FirstOrDefaultAsync(userEmail => userEmail.NormalizedEmail.Equals(NormalizeEmail(signUpForm.Email)));

            if (userEmail == null || userEmail.EmailConfirmed)
            {
                return NotFound();
            }

            if (userEmail.ConfirmationCode != signUpForm.ConfirmationCode)
            {
                Context.UserEmails.Remove(userEmail);
                await Context.SaveChangesAsync();
                return NotFound();
            }

            var (identityResult, user) = await UserManager.AddUserAsync(NormalizeHandle(signUpForm.Handle), signUpForm.Name, signUpForm.Password, signUpForm.Visibility, userEmail);

            if (!identityResult.Succeeded)
            {
                // TODO log errors
                return Problem();
            }

            await signInManager.SignInAsync(user, isPersistent: signUpForm.IsPersistent ?? false);

            return Ok(await GetAccountResponse());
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

        // TODO when changing password call UserManager.UpdateSecurityStampAsync(user)

        [HttpPost("sign-in")]
        [Consumes(MediaTypeNames.Multipart.FormData)]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostSignIn([FromForm] SignInForm signInForm)
        {
            var user = await Context.GetUserAsync(NormalizeEmail(signInForm.Email));

            if (user == null)
            {
                return Unauthorized();
            }

            var signInResult = await signInManager.PasswordSignInAsync(user, signInForm.Password, signInForm.IsPersistent ?? false, lockoutOnFailure: true);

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

            if (TryGetUserId(out Guid userId))
            {
                var user = await Context.Users.FirstOrDefaultAsync(user => user.Id == userId);

                if (user != null)
                {
                    response.IsAuthenticated = true;
                    response.IsTrusted = await Context.IsTrusted(User);
                    response.UserId = user.Id;
                    response.UserHandle = user.Handle;
                    response.Visibility = user.Visibility.ToString();

                    var spaces = await Context.Spaces.Where(space => space.UserRelationships.Any(userSpaceRelationship => userSpaceRelationship.SourceUserId == userId && userSpaceRelationship.Label == UserSpaceRelationshipLabel.IsOwned)).ToListAsync();

                    if (spaces.Count != 0)
                    {
                        response.Spaces = await Task.WhenAll(spaces.Select(space => space.ToSpaceResultAsync(IsAuthenticated)));
                    }
                }
            }

            return response;
        }
    }
}
