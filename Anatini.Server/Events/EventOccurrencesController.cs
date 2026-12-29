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

            if (TryGetRequesterAccountId(out Guid requesterAccountId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Include(eventOccurrence => eventOccurrence.AccountRelationships.Where(accountContentRelationship => accountContentRelationship.SourceAccountId == requesterAccountId))
                    .Include(eventOccurrence => eventOccurrence.Profile)
                        .ThenInclude(profile => profile!.AccountRelationships.Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId))
                    .ApplyFilters(requesterAccountId, eventOccurrencesQuery: eventOccurrencesQuery);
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
