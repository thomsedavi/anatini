using System.Net.Mime;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Context.Entities.Extensions;
using Anatini.Server.Dtos.Works;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Works
{
    [ApiController]
    [Route("api/spaces/{spaceHandle}/works")]
    public class SpaceWorksController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpPost]
        [Authorize(Policy = "IsTrusted")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostWork(string spaceHandle, [FromForm] CreateWork createWork) => await UsingProfileSummaryDtoAsync<Space>(spaceHandle, async (profileSummary) =>
        {
           var validationResult = HtmlContentService.ValidateAndNormalizeHtml(createWork.Body);

           if (validationResult.ErrorMessage != null)
           {
               return BadRequest(new { error = validationResult.ErrorMessage });
           }
           else if (validationResult.SanitizedHtml == null)
           {
               return BadRequest(new { error = "Unknown error" });
           }

            var work = Context.AddProfileWorkAsync(createWork.Title, validationResult.SanitizedHtml, createWork.Visibility, profileSummary.Id, createWork.Status ?? Status.Published, DateTime.UtcNow, NormalizeHandleOrNull(createWork.Handle));

            await Context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWork), new { spaceHandle = profileSummary.Handle, workHandle = work.Handle }, await WorkDto.FromEntity(work).ToWorkResultAsync(BlobService, workProfileSummary: profileSummary));
        }, new ContextSettings { AccessRequired = true });

        [Authorize]
        [HttpPatch("{workHandle}")]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchWork(string spaceHandle, string workHandle, [FromForm] UpdateWork updateWork) => await UsingProfileContentAsync<Space, Work>(spaceHandle, workHandle, async (work, workSpace) =>
        {
            if (updateWork.Title != null)
            {
                work.Title = updateWork.Title;
            }

            if (updateWork.Body != null)
            {
                var validationResult = HtmlContentService.ValidateAndNormalizeHtml(updateWork.Body);

                if (validationResult.ErrorMessage != null)
                {
                    return BadRequest(new { error = validationResult.ErrorMessage });
                }
                else if (validationResult.SanitizedHtml == null)
                {
                    return BadRequest(new { error = "Unknown error" });
                }

                work.Body = validationResult.SanitizedHtml;
            }

            if (updateWork.Visibility.HasValue)
            {
                work.Visibility = updateWork.Visibility.Value;
            }

            if (updateWork.Status.HasValue)
            {
                work.Status = updateWork.Status.Value;
            }

            if (Request.TryGetFormValue(nameof(UpdateWork.PublishedAtNz), out string value))
            {
                if (value == "")
                {
                    work.PublishedAtUtc = null;
                }
                else if (DateTime.TryParse(value, out DateTime publishedAtNz))
                {
                    work.PublishedAtUtc = publishedAtNz.ConvertNzToUtc().Truncate();
                }
                else
                {
                    return Problem();
                }
            }

            work.UpdatedAtUtc = DateTime.UtcNow;

            await Context.SaveChangesAsync();

            return Ok(await WorkDto.FromEntity(work).ToWorkResultAsync(BlobService, workProfileSummary: workSpace));
        }, new ContextSettings { AccessRequired = true, AsNoTracking = false });

        [HttpGet("{workHandle}")]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetWork(string spaceHandle, string workHandle) => await UsingProfileWorkDtoAsync<Space>(spaceHandle, workHandle, async (work, workSpace) =>
        {
            return Ok(await work.ToWorkResultAsync(BlobService, workProfileSummary: workSpace));
        }, new ContextSettings { IncludeRelationships = true });

        [HttpGet]
        public async Task<IActionResult> GetWorks(string spaceHandle, [FromQuery] WorksQuery worksQuery) => await UsingProfileSummaryDtoAsync<Space>(spaceHandle, async (workSpace) =>
        {
            var utcNow = DateTime.UtcNow;

            var worksQueryable = Context.Works.AsQueryable();

            worksQueryable = worksQueryable.AsNoTracking();

            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                worksQueryable = worksQueryable
                    .Include(work => work.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId))
                    .ApplyFilters(requesterProfileId, worksQuery: worksQuery, worksProfileId: workSpace.Id);
            }
            else
            {
                worksQueryable = worksQueryable
                    .ApplyFilters(worksProfileId: workSpace.Id);
            }

            if (worksQuery.LastTitle != null && worksQuery.LastWorkId.HasValue)
            {
                worksQueryable = worksQueryable
                    .Where(work => string.Compare(work.Title, worksQuery.LastTitle) > 0 || (work.Title == worksQuery.LastTitle && work.Id > worksQuery.LastWorkId.Value));
            }

            var works = await worksQueryable
                .OrderBy(work => work.Title)
                .ThenBy(work => work.Id)
                .Take(worksQuery.PageSize ?? 10)
                .Select(IsAuthenticated ? WorkDto.ProjectionWithRelationships : WorkDto.Projection)
                .ToListAsync();

            if (works == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(works.Select(work => work.ToWorkResultAsync(BlobService, workProfileSummary: workSpace))));
        });

        [Authorize]
        [HttpPost("{workHandle}/bookmark")]
        public async Task<IActionResult> PostWorkBookmark(string spaceHandle, string workHandle) => await UsingProfileContentAsync<Space, Work>(spaceHandle, workHandle, async (work, _) =>
        {
            return await AddContentRelationship(work.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpDelete("{workHandle}/bookmark")]
        public async Task<IActionResult> DeleteWorkBookmark(string spaceHandle, string workHandle) => await UsingProfileContentAsync<Space, Work>(spaceHandle, workHandle, async (work, _) =>
        {
            return await DeleteContentRelationship(work.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpPost("{workHandle}/like")]
        public async Task<IActionResult> PostWorkLike(string spaceHandle, string workHandle) => await UsingProfileContentAsync<Space, Work>(spaceHandle, workHandle, async (work, _) =>
        {
            return await AddContentRelationship(work.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpDelete("{workHandle}/like")]
        public async Task<IActionResult> DeleteWorkLike(string spaceHandle, string workHandle) => await UsingProfileContentAsync<Space, Work>(spaceHandle, workHandle, async (work, _) =>
        {
            return await DeleteContentRelationship(work.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpPost("{workHandle}/hide")]
        public async Task<IActionResult> PostWorkHide(string spaceHandle, string workHandle) => await UsingProfileContentAsync<Space, Work>(spaceHandle, workHandle, async (work, _) =>
        {
            return await AddContentRelationship(work.Id, ProfileContentRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{workHandle}/hide")]
        public async Task<IActionResult> DeleteWorkHide(string spaceHandle, string workHandle) => await UsingProfileContentAsync<Space, Work>(spaceHandle, workHandle, async (work, _) =>
        {
            return await DeleteContentRelationship(work.Id, ProfileContentRelationshipLabel.IsHidden);
        });
    }
}
