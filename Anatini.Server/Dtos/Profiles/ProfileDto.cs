using Anatini.Server.Dtos.Accounts;
using Anatini.Server.Enums;

namespace Anatini.Server.Dtos.Profiles
{
    public abstract class ProfileDto
    {
        public required Guid Id { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public string? About { get; set; }
        public required Visibility Visibility { get; set; }
        public ImageDto? IconImage { get; set; }
        public required ICollection<ProfileSettingDto> Settings { get; set; }
        public ICollection<AccountProfileRelationshipSummaryDto>? ReceivedAccountRelationships { get; set; }
        public ICollection<ProfileProfileRelationshipSummaryDto>? ReceivedProfileRelationships { get; set; }
    }

    public class ProfileSettingDto
    {
        public required string Key { get; set; }
        public required string Value { get; set; }
    }

    public class ProfileProfileRelationshipSummaryDto
    {
        public required ProfileProfileRelationshipLabel Label { get; set; }
    }

    public class ProfileContentRelationshipSummaryDto
    {
        public required ProfileContentRelationshipLabel Label { get; set; }
    }
}
