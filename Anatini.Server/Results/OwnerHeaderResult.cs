namespace Anatini.Server.Results
{
    public class OwnerHeaderResult
    {
        public required Guid Id { get; set; }
        public required string Type { get; set; }
        public required string Name { get; set; }
        public ImageResult? IconImage { get; set; }
        public required string Handle { get; set; }
        public bool? IsFollowed { get; set; }
    }
}
