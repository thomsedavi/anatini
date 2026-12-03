using Anatini.Server.Context.Entities;
using Anatini.Server.Images.Services;
using Anatini.Server.Results;
using Anatini.Server.Utils;

namespace Anatini.Server.Events
{
    public static class EventExtensions
    {
        public static async Task<EventResult> ToEventResultAsync(this Event @event, Guid? userId, ApplicationUser? eventUser = null, Space? eventSpace = null)
        {
            eventUser ??= @event.User;
            eventSpace ??= @event.Space;

            var (isBookmarked, isHidden, isLiked, isCollected, isOwned, _) = await ContentHelper.GetUserContentDetails(@event, userId, eventUser, eventSpace);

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
                IsOwned = isOwned,
                HasRecurrenceRule = @event.RecurrenceRule != null
            };
        }

        public static async Task<EventOccurrenceResult> ToEventOccurrenceResultAsync(this EventOccurrence eventOccurrence, Guid? userId, IBlobService? blobService = null, ApplicationUser? eventOccurrenceUser = null, Space? eventOccurrenceSpace = null)
        {
            var @event = eventOccurrence.GetEvent();
            eventOccurrenceUser ??= eventOccurrence.User;
            eventOccurrenceSpace ??= eventOccurrence.Space;

            var (isBookmarked, isHidden, isLiked, isCollected, isOwned, ownerHeader) = await ContentHelper.GetUserContentDetails(eventOccurrence, userId, eventOccurrenceUser, eventOccurrenceSpace, blobService);

            return new EventOccurrenceResult
            {
                Id = eventOccurrence.Id,
                EventHeader = new EventHeaderResult
                {
                    Id = @event.Id,
                    Handle = @event.Handle,
                    HasRecurrenceRule = @event.RecurrenceRule != null
                },
                OwnerHeader = ownerHeader,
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
                IsOwned = isOwned
            };
        }

        public static Event GetEvent(this EventOccurrence eventOccurrence)
        {
            return eventOccurrence.Parent as Event ?? throw new InvalidOperationException();
        }
    }
}
