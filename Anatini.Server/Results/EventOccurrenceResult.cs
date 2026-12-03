namespace Anatini.Server.Results
{
    public class EventOccurrenceResult : ContentResult
    {
        public required DateTime StartsAtNz { get; set; }
        public required DateTime EndsAtNz { get; set; }
        public required string Title { get; set; }
        public required EventHeaderResult EventHeader { get; set; }
    }
}
