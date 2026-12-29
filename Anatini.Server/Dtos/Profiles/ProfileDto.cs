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
        public ICollection<AccountProfileRelationshipSummaryDto>? AccountRelationships { get; set; }
        public virtual ICollection<ProfileSettingDto> Settings { get; set; } = [];
    }

    public class ProfileSettingDto
    {
        public required string Key { get; set; }
        public required string Value { get; set; }
    }
}
