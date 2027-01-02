using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Enums;

namespace Anatini.Server.Dtos.Content
{
    public abstract class ContentDto
    {
        public required Guid Id { get; set; }
        public required Guid ProfileId { get; set; }
        public required string Handle { get; set; }
        public string? Title { get; set; }
        public required string Body { get; set; }
        public required Status Status { get; set; }
        public required Visibility Visibility { get; set; }
        public DateTime? PublishedAtUtc { get; set; }
        public ICollection<ProfileContentRelationshipSummaryDto>? ReceivedProfileRelationships { get; set; }
    }
}
