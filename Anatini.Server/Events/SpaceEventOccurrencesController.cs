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
    public class SpaceEventOccurrencesController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpGet]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEventOccurrences(string spaceHandle, [FromQuery] EventOccurrencesQuery eventOccurrencesQuery) => await UsingProfileSummaryDtoAsync<Space>(spaceHandle, async (profileSummary) =>
        {
            var utcNow = DateTime.UtcNow;

            var eventOccurrencesQueryable = Context.EventOccurrences.AsQueryable();

            eventOccurrencesQueryable = eventOccurrencesQueryable
                .AsNoTracking()
                .Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Include(eventOccurrence => eventOccurrence.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId))
                    .ApplyFilters(requesterProfileId, eventOccurrencesQuery: eventOccurrencesQuery, eventOccurrencesProfileId: profileSummary.Id);
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .ApplyFilters(eventOccurrencesQuery: eventOccurrencesQuery, eventOccurrencesProfileId: profileSummary.Id);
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

            return Ok(await Task.WhenAll(eventOccurrences.Select(eventOccurrence => eventOccurrence.ToEventOccurrenceResultAsync(BlobService, profileSummary))));
        });

        [Authorize]
        [HttpPost("{eventOccurrenceHandle}/bookmark")]
        public async Task<IActionResult> PostEventOccurrenceBookmark(string spaceHandle, string eventOccurrenceHandle) => await UsingProfileContentAsync<Space, EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpDelete("{eventOccurrenceHandle}/bookmark")]
        public async Task<IActionResult> DeleteEventOccurrenceBookmark(string spaceHandle, string eventOccurrenceHandle) => await UsingProfileContentAsync<Space, EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpPost("{eventOccurrenceHandle}/like")]
        public async Task<IActionResult> PostEventOccurrenceLike(string spaceHandle, string eventOccurrenceHandle) => await UsingProfileContentAsync<Space, EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpDelete("{eventOccurrenceHandle}/like")]
        public async Task<IActionResult> DeleteEventOccurrenceLike(string spaceHandle, string eventOccurrenceHandle) => await UsingProfileContentAsync<Space, EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpPost("{eventOccurrenceHandle}/hide")]
        public async Task<IActionResult> PostEventOccurrenceHide(string spaceHandle, string eventOccurrenceHandle) => await UsingProfileContentAsync<Space, EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{eventOccurrenceHandle}/hide")]
        public async Task<IActionResult> DeleteEventOccurrenceHide(string spaceHandle, string eventOccurrenceHandle) => await UsingProfileContentAsync<Space, EventOccurrence>(spaceHandle, eventOccurrenceHandle, async (eventOccurrence, _) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsHidden);
        });
    }
}
