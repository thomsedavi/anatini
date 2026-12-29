using System.Net.Mime;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Spaces;
using Anatini.Server.Enums;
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
            var spaces = await Context.Spaces
                .AsNoTracking()
                .Where(space => space.AccountRelationships.Any(userSpaceRelationship => userSpaceRelationship.SourceAccountId == account.Id && userSpaceRelationship.Label == AccountProfileRelationshipLabel.IsOwned))
                .Select(IsAuthenticated ? SpaceDto.ProjectionWithRelationships : SpaceDto.Projection)
                .ToListAsync();

            if (spaces == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(spaces.Select(space => space.ToSpaceResultAsync(BlobService))));
        });
    }
}
