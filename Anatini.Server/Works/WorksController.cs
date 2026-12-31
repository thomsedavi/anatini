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

            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                worksQueryable = worksQueryable
                    .Include(work => work.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId))
                    .Include(work => work.Profile)
                        .ThenInclude(profile => profile!.ReceivedProfileRelationships.Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == requesterProfileId))
                    .ApplyFilters(requesterProfileId, worksQuery: worksQuery);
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

            return Ok(await Task.WhenAll(works.Select(work => work.ToWorkResultAsync(BlobService))));
        }

        [Authorize]
        [HttpPost("{workId:guid}/bookmark")]
        public async Task<IActionResult> PostWorkBookmark(Guid workId) => await UsingWorkDtoAsync(workId, async (work) =>
        {
            return await AddContentRelationship(work.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpDelete("{workId:guid}/bookmark")]
        public async Task<IActionResult> DeleteWorkBookmark(Guid workId) => await UsingWorkDtoAsync(workId, async (work) =>
        {
            return await DeleteContentRelationship(work.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpPost("{workId:guid}/like")]
        public async Task<IActionResult> PostWorkLike(Guid workId) => await UsingWorkDtoAsync(workId, async (work) =>
        {
            return await AddContentRelationship(work.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpDelete("{workId:guid}/like")]
        public async Task<IActionResult> DeleteWorkLike(Guid workId) => await UsingWorkDtoAsync(workId, async (work) =>
        {
            return await DeleteContentRelationship(work.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpPost("{workId:guid}/hide")]
        public async Task<IActionResult> PostWorkHide(Guid workId) => await UsingWorkDtoAsync(workId, async (work) =>
        {
            return await AddContentRelationship(work.Id, ProfileContentRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{workId:guid}/hide")]
        public async Task<IActionResult> DeleteWorkHide(Guid workId) => await UsingWorkDtoAsync(workId, async (work) =>
        {
            return await DeleteContentRelationship(work.Id, ProfileContentRelationshipLabel.IsHidden);
        });
    }
}
