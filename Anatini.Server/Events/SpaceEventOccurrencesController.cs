using System.Net.Mime;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Events;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Events
{
    [ApiController]
    [Route("api/spaces/{spaceHandle}/event-occurrences")]
    public class SpaceEventOccurrencesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IBlobService blobService) : AnatiniControllerBase(context, userManager, blobService)
    {
        [HttpGet]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEventOccurrences(string spaceHandle, [FromQuery] EventOccurrencesQuery eventOccurrencesQuery) => await UsingSpaceDtoAsync(spaceHandle, async (eventOccurrenceSpace) =>
        {
            var utcNow = DateTime.UtcNow;

            var eventOccurrencesQueryable = Context.EventOccurrences.AsQueryable();

            eventOccurrencesQueryable = eventOccurrencesQueryable
                .AsNoTracking()
                .Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetUserId(out Guid sourceUserId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Include(eventOccurrence => eventOccurrence.UserRelationships.Where(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId))
                    .ApplyFilters(sourceUserId, eventOccurrencesQuery: eventOccurrencesQuery, eventOccurrencesSpaceId: eventOccurrenceSpace.Id);
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .ApplyFilters(eventOccurrencesQuery: eventOccurrencesQuery, eventOccurrencesSpaceId: eventOccurrenceSpace.Id);
            }

            eventOccurrencesQueryable = eventOccurrencesQueryable
                .Where(eventOccurrence => eventOccurrence.StartsAtUtc >= utcNow);

            var eventOccurrences = await eventOccurrencesQueryable
                .OrderBy(eventOccurrence => eventOccurrence.StartsAtUtc)
                .ThenBy(eventOccurrence => eventOccurrence.Id)
                .Take(10)
                .Select(IsAuthenticated ? EventOccurrenceDto.ProjectionWithRelationships : EventOccurrenceDto.Projection)
                .ToListAsync();

            if (eventOccurrences == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(eventOccurrences.Select(eventOccurrence => eventOccurrence.ToEventOccurrenceResultAsync(UserIdOrNull, BlobService, eventOccurrenceSpace: eventOccurrenceSpace))));
        });

        [Authorize]
        [HttpPost("{eventOccurrenceHandle}/bookmark")]
        public async Task<IActionResult> PostEventOccurrenceBookmark(string spaceHandle, string eventOccurrenceHandle) => await UsingSpaceContentAsync<EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, UserContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpDelete("{eventOccurrenceHandle}/bookmark")]
        public async Task<IActionResult> DeleteEventOccurrenceBookmark(string spaceHandle, string eventOccurrenceHandle) => await UsingSpaceContentAsync<EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, UserContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpPost("{eventOccurrenceHandle}/like")]
        public async Task<IActionResult> PostEventOccurrenceLike(string spaceHandle, string eventOccurrenceHandle) => await UsingSpaceContentAsync<EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, UserContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpDelete("{eventOccurrenceHandle}/like")]
        public async Task<IActionResult> DeleteEventOccurrenceLike(string spaceHandle, string eventOccurrenceHandle) => await UsingSpaceContentAsync<EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, UserContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpPost("{eventOccurrenceHandle}/hide")]
        public async Task<IActionResult> PostEventOccurrenceHide(string spaceHandle, string eventOccurrenceHandle) => await UsingSpaceContentAsync<EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, UserContentRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{eventOccurrenceHandle}/hide")]
        public async Task<IActionResult> DeleteEventOccurrenceHide(string spaceHandle, string eventOccurrenceHandle) => await UsingSpaceContentAsync<EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, UserContentRelationshipLabel.IsHidden);
        });
    }
}
