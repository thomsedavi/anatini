using Anatini.Server.Enums;

namespace Anatini.Server.Dtos
{
    public class SpaceSummaryDto
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public required Visibility Visibility { get; set; }
        public ImageDto? IconImage { get; set; }

        public ICollection<UserSpaceRelationshipDto>? UserRelationships { get; set; }
    }
}
