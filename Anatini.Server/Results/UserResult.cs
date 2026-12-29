namespace Anatini.Server.Results
{
    public class UserResult
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public string? About { get; set; }
        public required string Visibility { get; set; }
        public ImageResult? IconImage { get; set; }
        public bool? IsTrusted { get; set; }
        public bool? IsFollowed { get; set; }
        public bool? IsHidden { get; set; }
        public bool? IsEditable { get; set; }
        public required Dictionary<string, string> Settings { get; set; }
    }
}
