namespace Anatini.Server.Results
{
    public class SpaceSummaryResult
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public required string Visibility { get; set; }
    }
}
