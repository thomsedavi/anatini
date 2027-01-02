using System.Net.Mime;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Context.Extensions;
using Anatini.Server.Dtos.Spaces;
using Anatini.Server.Expressions;
using Anatini.Server.Images.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Spaces
{
    [ApiController]
    [Route("api/accounts/{accountId:guid}/spaces")]
    public class AccountSpacesController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpGet]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSpaces(Guid accountId) => await UsingAccountDtoAsync(accountId, async (account) =>
        {
            var spacesQuery = Context.Spaces
                .AsNoTracking()
                .Where(ProfileExpressions.ProfileIsOwnedByAccount<Space>(account.Id));

            var selector = SpaceDto.Projection;

            if (!TryGetRequesterIds(out Guid requesterAccountId, out Guid requesterProfileId))
            {
                spacesQuery = spacesQuery
                    .Where(ProfileExpressions.ProfileIsVisibleToPublic<Space>());
            }
            else
            {
                if (!await Context.IsTrusted(requesterAccountId))
                {
                    spacesQuery = spacesQuery
                        .Where(ProfileExpressions.ProfileIsVisibleToUntrustedAccount<Space>(requesterAccountId));
                }
                else
                {
                    spacesQuery = spacesQuery
                        .Where(ProfileExpressions.ProfileIsVisibleToTrustedAccount<Space>(requesterAccountId));
                }

                selector = SpaceDto.ProjectionWithRelationships(requesterAccountId, requesterProfileId);
            }

            var spaces = await spacesQuery
                .Select(selector)
                .ToListAsync();

            if (spaces == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(spaces.Select(space => space.ToSpaceResultAsync(BlobService))));
        });
    }
}
