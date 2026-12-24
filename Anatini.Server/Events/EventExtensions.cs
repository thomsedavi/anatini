using Anatini.Server.Contents;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos;
using Anatini.Server.Dtos.Events;
using Anatini.Server.Dtos.Users;
using Anatini.Server.Enums;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Utils;

namespace Anatini.Server.Events
{
    public static class EventExtensions
    {
        public static async Task<EventResult> ToEventResultAsync(this EventDto @event, Guid? userId, UserSummaryDto? eventUser = null, SpaceSummaryDto? eventSpace = null)
        {
            if (@event is EventWithOwnersDto eventWithOwners)
            {
                eventUser ??= eventWithOwners.User;
                eventSpace ??= eventWithOwners.Space;
            }

            var (isBookmarked, isHidden, isLiked, isCollected, isEditable, _) = await ContentHelper.GetUserContentDetails(@event, userId, eventUser, eventSpace);

            return new EventResult
            {
                Id = @event.Id,
                Handle = @event.Handle,
                StartsAtNz = @event.StartsAtUtc.ConvertUtcToNz(),
                EndsAtNz = @event.EndsAtUtc?.ConvertUtcToNz(),
                Title = @event.Title ?? throw new InvalidOperationException(),
                Body = @event.Body,
                Visibility = @event.Visibility.ToString(),
                Status = @event.Status.ToString(),
                IsBookmarked = isBookmarked,
                IsHidden = isHidden,
                IsLiked = isLiked,
                IsCollected = isCollected,
                IsEditable = isEditable,
                HasRecurrenceRule = @event.RecurrenceRule != null
            };
        }

        public static async Task<EventOccurrenceResult> ToEventOccurrenceResultAsync(this EventOccurrenceDto eventOccurrence, Guid? userId, IBlobService? blobService = null, UserSummaryDto? eventOccurrenceUser = null, SpaceSummaryDto? eventOccurrenceSpace = null)
        {
            var @event = eventOccurrence.Event ?? throw new InvalidOperationException();

            if (eventOccurrence is EventOccurrenceWithOwnersDto eventOccurrenceWithOwners)
            {
                eventOccurrenceUser ??= eventOccurrenceWithOwners.User;
                eventOccurrenceSpace ??= eventOccurrenceWithOwners.Space;
            }

            var (isBookmarked, isHidden, isLiked, isCollected, isEditable, owner) = await ContentHelper.GetUserContentDetails(eventOccurrence, userId, eventOccurrenceUser, eventOccurrenceSpace, blobService);

            return new EventOccurrenceResult
            {
                Id = eventOccurrence.Id,
                Event = new EventSummaryResult
                {
                    Id = @event.Id,
                    Handle = @event.Handle,
                    HasRecurrenceRule = @event.RecurrenceRule != null
                },
                Owner = owner,
                Handle = eventOccurrence.Handle,
                StartsAtNz = eventOccurrence.StartsAtUtc.ConvertUtcToNz(),
                EndsAtNz = eventOccurrence.EndsAtUtc.ConvertUtcToNz(),
                Title = eventOccurrence.Title ?? throw new InvalidOperationException(),
                Body = eventOccurrence.Body,
                Visibility = eventOccurrence.Visibility.ToString(),
                Status = eventOccurrence.Status.ToString(),
                IsBookmarked = isBookmarked,
                IsHidden = isHidden,
                IsLiked = isLiked,
                IsCollected = isCollected,
                IsEditable = isEditable
            };
        }

        public static IQueryable<EventOccurrence> ApplyFilters(this IQueryable<EventOccurrence> eventOccurrencesQueryable, Guid? sourceUserId = null, EventOccurrencesQuery? eventOccurrencesQuery = null, Guid? eventOccurrencesUserId = null, Guid? eventOccurrencesSpaceId = null)
        {
            var utcNow = DateTime.UtcNow;

            if (sourceUserId.HasValue)
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Where(eventOccurrence => (eventOccurrence.Visibility & (Visibility.Public | Visibility.Protected)) != 0);

                if (eventOccurrencesQuery != null)
                {
                    eventOccurrencesQueryable = eventOccurrencesQueryable
                        .ApplyContentsFilters(sourceUserId.Value, eventOccurrencesQuery, eventOccurrencesUserId, eventOccurrencesSpaceId);
                }
            }
            else
            {
                eventOccurrencesQueryable = eventOccurrencesQueryable
                    .Where(eventOccurrence => eventOccurrence.Visibility == Visibility.Public)
                    .Where(eventOccurrence => eventOccurrence.Status == Status.Published)
                    .Where(eventOccurrence => !eventOccurrence.PublishedAtUtc.HasValue || eventOccurrence.PublishedAtUtc.Value < utcNow);
            }

            return eventOccurrencesQueryable;
        }

    }
}
