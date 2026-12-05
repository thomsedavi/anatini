namespace Anatini.Server.Dtos.Events
{
    public class EventSummaryDto
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public string? RecurrenceRule { get; set; }
    }
}
