using Anatini.Server.Context;
using Anatini.Server.Context.Entities;
using Anatini.Server.Context.Entities.Extensions;
using Anatini.Server.Dtos.Events;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Anatini.Server.Events
{
    [ApiController]
    [Route("api/users/{userHandle}/events")]
    public class UserEventsController(ApplicationDbContext context, UserManager<Account> accountManager, IBlobService blobService) : AnatiniControllerBase(context, accountManager, blobService)
    {
        [HttpPost]
        [Authorize(Policy = "IsTrusted")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostEvent(string userHandle, [FromForm] CreateEvent createEvent) => await UsingProfileSummaryDtoAsync<User>(userHandle, async (profileSummary) =>
        {
            var validationResult = HtmlContentService.ValidateAndNormalizeHtml(createEvent.Body);
            
            if (validationResult.ErrorMessage != null)
            {
                return BadRequest(new { error = validationResult.ErrorMessage });
            }
            else if (validationResult.SanitizedHtml == null)
            {
                return BadRequest(new { error = "Unknown error" });
            }

            var @event = Context.AddProfileEvent(profileSummary.Id, createEvent, createEvent.Status ?? Status.Published, validationResult.SanitizedHtml);

            Context.AddEventOccurrences(@event, createEvent.Status ?? Status.Published);

            await Context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEvent), new {userHandle = profileSummary.Handle, eventHandle = @event.Handle }, await EventDto.FromEntity(@event).ToEventResultAsync(eventProfileSummary: profileSummary));
        }, new ContextSettings { AccessRequired = true });

        [HttpGet("{eventHandle}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEvent(string userHandle, string eventHandle) => await UsingProfileEventDtoAsync<User>(userHandle, eventHandle, async (@event, eventUserSummary) =>
        {
            return Ok(await @event.ToEventResultAsync(eventProfileSummary: eventUserSummary));
        });

        [HttpGet("{eventHandle}/occurrences")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEventOccurrences(string userHandle, string eventHandle, DateTime? lastStartsAtUtc, int pageSize = 20) => await UsingProfileContentAsync<User, Event>(userHandle, eventHandle, async (@event, eventOccurrenceProfileSummary) =>
        {
            var eventOccurrencesQueryable = Context.EventOccurrences.AsQueryable();

            eventOccurrencesQueryable = eventOccurrencesQueryable
                .AsNoTracking()
                .Where(eventOccurrence => eventOccurrence.ParentId == @event.Id)
                .Include(eventOccurrence => eventOccurrence.Parent);

            if (TryGetRequesterProfileId(out Guid requesterProfileId))
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Include(eventOccurrence => eventOccurrence.ReceivedProfileRelationships.Where(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId));

                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => (eventOccurrence.Visibility & (Visibility.Public | Visibility.Protected)) != 0);
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.Visibility == Visibility.Public);
            }

            if (lastStartsAtUtc.HasValue)
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable.Where(eventOccurrence => eventOccurrence.StartsAtUtc < lastStartsAtUtc.Value);
            }

            var eventOccurrences = await eventOccurrencesQueryable
                .OrderBy(eventOccurrence => eventOccurrence.StartsAtUtc)
                .Take(pageSize)
                .Select(IsAuthenticated ? EventOccurrenceDto.ProjectionWithRelationships : EventOccurrenceDto.Projection)
                .ToListAsync();

            if (eventOccurrences == null)
            {
                return Problem();
            }

            return Ok(await Task.WhenAll(eventOccurrences.Select(eventOccurrence => eventOccurrence.ToEventOccurrenceResultAsync(eventOccurrenceProfileSummary: eventOccurrenceProfileSummary))));
        });

        [Authorize]
        [HttpPatch("{eventHandle}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PatchEvent(string userHandle, string eventHandle, [FromForm] UpdateEvent updateEvent) => await UsingProfileContentAsync<User, Event>(userHandle, eventHandle, async (@event, _) =>
        {
            if (@event.RecurrenceRule != null)
            {
                // Recurrence rules aren't supported yet
                return Problem();
            }

            var child = @event.Children.FirstOrDefault();

            if (child is not EventOccurrence eventOccurrence)
            {
                return Problem();
            }

            if (updateEvent.Title != null)
            {
                @event.Title = eventOccurrence.Title = updateEvent.Title;
            }

            if (updateEvent.Body != null)
            {
                var validationResult = HtmlContentService.ValidateAndNormalizeHtml(updateEvent.Body);

                if (validationResult.ErrorMessage != null)
                {
                    return BadRequest(new { error = validationResult.ErrorMessage });
                }
                else if (validationResult.SanitizedHtml == null)
                {
                    return BadRequest(new { error = "Unknown error" });
                }

                @event.Body = eventOccurrence.Body = validationResult.SanitizedHtml;
            }

            if (updateEvent.StartsAtNz.HasValue)
            {
                @event.StartsAtUtc = eventOccurrence.StartsAtUtc = updateEvent.StartsAtNz.Value.ConvertNzToUtc();
            }

            if (updateEvent.EndsAtNz.HasValue)
            {
                @event.EndsAtUtc = eventOccurrence.EndsAtUtc = updateEvent.EndsAtNz.Value.ConvertNzToUtc();
            }

            if (updateEvent.Visibility.HasValue)
            {
                @event.Visibility = eventOccurrence.Visibility = updateEvent.Visibility.Value;
            }

            if (updateEvent.Status.HasValue)
            {
                @event.Status = eventOccurrence.Status = updateEvent.Status.Value;
            }

            @event.UpdatedAtUtc = eventOccurrence.UpdatedAtUtc = DateTime.UtcNow;

            await Context.SaveChangesAsync();

            return NoContent();
        }, new ContextSettings { AccessRequired = true, AsNoTracking = false, IncludeChildren = true });

        [HttpGet("{eventHandle}/occurrences/{eventOccurrenceHandle}")]
        public async Task<IActionResult> GetEventOccurrence(string userHandle, string eventHandle, string eventOccurrenceHandle) => await UsingProfileEventOccurrenceDtoAsync<User>(userHandle, eventHandle, eventOccurrenceHandle, async (eventOccurrence, eventOccurrenceProfile) =>
        {
            return Ok(await eventOccurrence.ToEventOccurrenceResultAsync(eventOccurrenceProfileSummary: eventOccurrenceProfile));
        });

        [Authorize]
        [HttpPost("{eventHandle}/occurrences/{eventOccurrenceHandle}/bookmark")]
        public async Task<IActionResult> PostEventOccurrenceBookmark(string userHandle, string eventHandle, string eventOccurrenceHandle) => await UsingProfileEventOccurrenceAsync<User>(userHandle, eventHandle, eventOccurrenceHandle, async (eventOccurrence) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpDelete("{eventHandle}/occurrences/{eventOccurrenceHandle}/bookmark")]
        public async Task<IActionResult> DeleteEventOccurrenceBookmark(string userHandle, string eventHandle, string eventOccurrenceHandle) => await UsingProfileEventOccurrenceAsync<User>(userHandle, eventHandle, eventOccurrenceHandle, async (eventOccurrence) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsBookmarked);
        });

        [Authorize]
        [HttpPost("{eventHandle}/occurrences/{eventOccurrenceHandle}/like")]
        public async Task<IActionResult> PostEventOccurrenceLike(string userHandle, string eventHandle, string eventOccurrenceHandle) => await UsingProfileEventOccurrenceAsync<User>(userHandle, eventHandle, eventOccurrenceHandle, async (eventOccurrence) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpDelete("{eventHandle}/occurrences/{eventOccurrenceHandle}/like")]
        public async Task<IActionResult> DeleteEventOccurrenceLike(string userHandle, string eventHandle, string eventOccurrenceHandle) => await UsingProfileEventOccurrenceAsync<User>(userHandle, eventHandle, eventOccurrenceHandle, async (eventOccurrence) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsLiked);
        });

        [Authorize]
        [HttpPost("{eventHandle}/occurrences/{eventOccurrenceHandle}/hide")]
        public async Task<IActionResult> PostEventOccurrenceHide(string userHandle, string eventHandle, string eventOccurrenceHandle) => await UsingProfileEventOccurrenceAsync<User>(userHandle, eventHandle, eventOccurrenceHandle, async (eventOccurrence) =>
        {
            return await AddContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsHidden);
        });

        [Authorize]
        [HttpDelete("{eventHandle}/occurrences/{eventOccurrenceHandle}/hide")]
        public async Task<IActionResult> DeleteEventOccurrenceHide(string userHandle, string eventHandle, string eventOccurrenceHandle) => await UsingProfileEventOccurrenceAsync<User>(userHandle, eventHandle, eventOccurrenceHandle, async (eventOccurrence) =>
        {
            return await DeleteContentRelationship(eventOccurrence.Id, ProfileContentRelationshipLabel.IsHidden);
        });
    }
}
