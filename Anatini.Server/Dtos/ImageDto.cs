namespace Anatini.Server.Dtos
{
    public class ImageDto
    {
        public required string BlobName { get; set; }
        public required string BlobContainerName { get; set; }
        public string? AltText { get; set; }
    }
}
