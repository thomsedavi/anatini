namespace Anatini.Server.Results
{
    public class WorkResult : ContentResult
    {
        public required string Title { get; set; }
        public DateTime? PublishedAtNz { get; set; }
    }
}
