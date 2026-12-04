namespace Anatini.Server.Results
{
    public class EventResult : ContentResult
    {
        public required DateTime StartsAtNz { get; set; }
        public DateTime? EndsAtNz { get; set; }
        public required string Title { get; set; }
        public required bool HasRecurrenceRule { get; set; }
    }

    public class EventSummaryResult
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required bool HasRecurrenceRule { get; set; }
    }
}
