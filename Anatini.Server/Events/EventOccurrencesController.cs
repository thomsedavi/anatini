using System.Net.Mime;
using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Events;
using Anatini.Server.Images.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Events
{
    [ApiController]
    [Route("api/event-occurrences")]
    public class EventOccurrencesController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpGet]
        [Produces(MediaTypeNames.Application.Json)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEventOccurrences([FromQuery] EventOccurrencesQuery eventOccurrencesQuery)
        {
            var utcNow = DateTime.UtcNow;

            var eventOccurrencesQueryable = Context.EventOccurrences.AsQueryable();

            eventOccurrencesQueryable = eventOccurrencesQueryable
                .AsNoTracking()
                .Include(eventOccurrence => eventOccurrence.Profile)
                    .ThenInclude(profile => profile!.Images)
                .Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Include(eventOccurrence => eventOccurrence.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId))
                    .Include(eventOccurrence => eventOccurrence.Profile)
                        .ThenInclude(profile => profile!.ReceivedProfileRelationships.Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == requesterProfileId))
                    .ApplyFilters(requesterProfileId, eventOccurrencesQuery: eventOccurrencesQuery);
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .ApplyFilters(eventOccurrencesQuery: eventOccurrencesQuery);
            }

            eventOccurrencesQueryable = eventOccurrencesQueryable
                .Where(eventOccurrence => eventOccurrence.StartsAtUtc >= utcNow);

            var eventOccurrences = await eventOccurrencesQueryable
                .OrderBy(eventOccurrence => eventOccurrence.StartsAtUtc)
                .ThenBy(eventOccurrence => eventOccurrence.Id)
                .Take(10)
                .Select(IsAuthenticated ? EventOccurrenceWithProfileDto.ProjectionWithRelationships : EventOccurrenceWithProfileDto.Projection)
                .ToListAsync();

            if (eventOccurrences == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(eventOccurrences.Select(eventOccurrence => eventOccurrence.ToEventOccurrenceResultAsync(BlobService))));
        }
    }
}
