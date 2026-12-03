namespace Anatini.Server.Results
{
    public class NoteResult : ContentResult
    {
        public string? Title { get; set; }
        public DateTime PublishedAtNz { get; set; }
    }
}
