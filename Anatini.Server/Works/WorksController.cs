using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Works;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Works
{
    [ApiController]
    [Route("api/works")]
    public class WorksController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetWorks([FromQuery] WorksQuery worksQuery)
        {
            var worksQueryable = Context.Works.AsQueryable();

            worksQueryable = worksQueryable
                .AsNoTracking()
                .Include(work => work.Profile)
                    .ThenInclude(profile => profile!.Images);

            if (TryGetAccountId(out Guid accountId))
            {
                worksQueryable = worksQueryable
                    .Include(work => work.AccountRelationships.Where(accountContentRelationship => accountContentRelationship.SourceAccountId == accountId))
                    .Include(work => work.Profile)
                        .ThenInclude(profile => profile!.AccountRelationships.Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == accountId))
                    .ApplyFilters(accountId, worksQuery: worksQuery);
            }
            else
            {
                worksQueryable = worksQueryable
                    .ApplyFilters();
            }

            if (worksQuery.LastTitle != null && worksQuery.LastWorkId.HasValue)
            {
                worksQueryable = worksQueryable
                    .Where(work => string.Compare(work.Title, worksQuery.LastTitle) > 0 || (work.Title == worksQuery.LastTitle && work.Id < worksQuery.LastWorkId.Value));
            }

            var works = await worksQueryable
                .OrderBy(work => work.Title)
                .ThenByDescending(work => work.Id)
                .Take(worksQuery.PageSize ?? 10)
                .Select(IsAuthenticated ? WorkWithProfileDto.ProjectionWithRelationships : WorkWithProfileDto.Projection)
                .ToListAsync();

            if (works == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(works.Select(work => work.ToWorkResultAsync(AccountIdOrNull, BlobService))));
        }

        [Authorize]
        [HttpPost("{workId:guid}/bookmark")]
        public async Task<IActionResult> PostWorkBookmark(Guid workId) => await UsingContentAsync<Work>(workId, async (work) =>
        {
            return await AddContentRelationship(work.Id, AccountContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpDelete("{workId:guid}/bookmark")]
        public async Task<IActionResult> DeleteWorkBookmark(Guid workId) => await UsingContentAsync<Work>(workId, async (work) =>
        {
            return await DeleteContentRelationship(work.Id, AccountContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpPost("{workId:guid}/like")]
        public async Task<IActionResult> PostWorkLike(Guid workId) => await UsingContentAsync<Work>(workId, async (work) =>
        {
            return await AddContentRelationship(work.Id, AccountContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpDelete("{workId:guid}/like")]
        public async Task<IActionResult> DeleteWorkLike(Guid workId) => await UsingContentAsync<Work>(workId, async (work) =>
        {
            return await DeleteContentRelationship(work.Id, AccountContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpPost("{workId:guid}/hide")]
        public async Task<IActionResult> PostWorkHide(Guid workId) => await UsingContentAsync<Work>(workId, async (work) =>
        {
            return await AddContentRelationship(work.Id, AccountContentRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{workId:guid}/hide")]
        public async Task<IActionResult> DeleteWorkHide(Guid workId) => await UsingContentAsync<Work>(workId, async (work) =>
        {
            return await DeleteContentRelationship(work.Id, AccountContentRelationshipLabel.IsHidden);
        });
    }
}
