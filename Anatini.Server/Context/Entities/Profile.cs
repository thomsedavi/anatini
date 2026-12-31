using Anatini.Server.Enums;

namespace Anatini.Server.Context.Entities
{
    public class Profile
    {
        public required Guid Id { get; set; }
        public required ProfileType Type { get; set; }
        public required string Handle { get; set; }
        public required string Name { get; set; }
        public string? About { get; set; }
        public required Visibility Visibility { get; set; }
        public required DateTime CreatedAtUtc { get; set; }
        public required DateTime UpdatedAtUtc { get; set; }

        public virtual ICollection<AccountProfileRelationship> ReceivedAccountRelationships { get; set; } = [];
        public virtual ICollection<ProfileContentRelationship> GivenContentRelationships { get; set; } = [];
        public virtual ICollection<ProfileProfileRelationship> GivenProfileRelationships { get; set; } = [];
        public virtual ICollection<ProfileProfileRelationship> ReceivedProfileRelationships { get; set; } = [];
        public virtual ICollection<Log> Logs { get; set; } = [];
        public virtual ICollection<ProfileHandle> Handles { get; set; } = [];
        public virtual ICollection<ProfileImage> Images { get; set; } = [];
        public virtual ICollection<Content> Contents { get; set; } = [];
        public virtual ICollection<ProfileSetting> Settings { get; set; } = [];
        public virtual ICollection<ProfileClaim> Claims { get; set; } = [];
    }

    public class User : Profile
    {
    }

    public class Space : Profile
    {
    }

    public class ProfileSetting
    {
        public required Guid ProfileId { get; set; }
        public required string Key { get; set; }
        public required string Value { get; set; }

        public virtual Profile Profile { get; set; } = null!;
    }

    public class ProfileHandle
    {
        public required Guid Id { get; set; }
        public required Guid ProfileId { get; set; }
        public required ProfileType Type { get; set; }
        public required string Handle { get; set; }
        public required DateTime CreatedAtUtc { get; set; }

        public virtual Profile Profile { get; set; } = null!;
    }

    public class ProfileImage
    {
        public required Guid ProfileId { get; set; }
        public required string Handle { get; set; }
        public required string BlobName { get; set; }
        public required string BlobContainerName { get; set; }
        public string? AltText { get; set; }
        public required DateTime CreatedAtUtc { get; set; }
        public required DateTime UpdatedAtUtc { get; set; }

        public virtual Profile Profile { get; set; } = null!;
    }

    public class ProfileProfileRelationship
    {
        public required Guid SourceProfileId { get; set; }
        public required Guid TargetProfileId { get; set; }
        public required ProfileProfileRelationshipLabel Label { get; set; }
        public required DateTime CreatedAtUtc { get; set; }

        public virtual Profile SourceProfile { get; set; } = null!;
        public virtual Profile TargetProfile { get; set; } = null!;
    }

    public class ProfileContentRelationship
    {
        public required Guid SourceProfileId { get; set; }
        public required Guid TargetContentId { get; set; }
        public required ProfileContentRelationshipLabel Label { get; set; }
        public required DateTime CreatedAtUtc { get; set; }

        public virtual Profile SourceProfile { get; set; } = null!;
        public virtual Content TargetContent { get; set; } = null!;
    }

    public class ProfileClaim
    {
        public required int Id { get; set; } = default!;
        public required Guid ProfileId { get; set; } = default!;
        public string? ClaimType { get; set; }
        public string? ClaimValue { get; set; }

        public virtual Profile Profile { get; set; } = null!;
    }
}
