using System.ComponentModel.DataAnnotations.Schema;
using Anatini.Server.Enums;
using Microsoft.AspNetCore.Identity;

namespace Anatini.Server.Context.Entities
{
    public class Account : IdentityUser<Guid>
    {
        public required DateTime CreatedAtUtc { get; set; }
        public required DateTime UpdatedAtUtc { get; set; }

        public virtual ICollection<AccountEmail> Emails { get; set; } = [];
        public virtual ICollection<Log> Logs { get; set; } = [];
        public virtual ICollection<AccountRole> Roles { get; set; } = [];
        public virtual ICollection<AccountToken> Tokens { get; set; } = [];
        public virtual ICollection<AccountLogin> Logins { get; set; } = [];
        public virtual ICollection<AccountClaim> Claims { get; set; } = [];
        public virtual ICollection<Content> Contents { get; set; } = [];
        public virtual ICollection<AccountProfileRelationship> ProfileRelationships { get; set; } = [];
        public virtual ICollection<AccountContentRelationship> ContentRelationships { get; set; } = [];
    }

    public class AccountEmail
    {
        public required Guid Id { get; set; }
        public Guid? AccountId { get; set; }
        public required string Email { get; set; }
        public required string NormalizedEmail { get; set; }
        public string? ConfirmationCode { get; set; }
        public required bool EmailConfirmed { get; set; }
        public required DateTime CreatedAtUtc { get; set; }
        public required DateTime UpdatedAtUtc { get; set; }

        public virtual Account? Account { get; set; }
    }

    public class AccountProfileRelationship
    {
        public required Guid SourceAccountId { get; set; }
        public required Guid TargetProfileId { get; set; }
        public required AccountProfileRelationshipLabel Label { get; set; }
        public required DateTime CreatedAtUtc { get; set; }

        public virtual Account SourceAccount { get; set; } = null!;
        public virtual Profile TargetProfile { get; set; } = null!;
    }

    public class AccountContentRelationship
    {
        public required Guid SourceAccountId { get; set; }
        public required Guid TargetContentId { get; set; }
        public required AccountContentRelationshipLabel Label { get; set; }
        public required DateTime CreatedAtUtc { get; set; }

        public virtual Account SourceAccount { get; set; } = null!;
        public virtual Content TargetContent { get; set; } = null!;
    }

    public class ApplicationRole : IdentityRole<Guid>
    {
        public virtual ICollection<AccountRole> AccountRoles { get; set; } = [];
        public virtual ICollection<ApplicationRoleClaim> RoleClaims { get; set; } = [];
    }

    public class AccountRole : IdentityUserRole<Guid>
    {
        [NotMapped]
        public Guid AccountId
        {
            get => UserId;
            set => UserId = value;
        }

        public virtual Account Account { get; set; } = null!;
        public virtual ApplicationRole Role { get; set; } = null!;
    }

    public class ApplicationRoleClaim : IdentityRoleClaim<Guid>
    {
        public virtual ApplicationRole Role { get; set; } = null!;
    }

    public class AccountClaim : IdentityUserClaim<Guid>
    {
        [NotMapped]
        public Guid AccountId
        {
            get => UserId;
            set => UserId = value;
        }

        public virtual Account Account { get; set; } = null!;
    }

    public class AccountLogin : IdentityUserLogin<Guid>
    {
        [NotMapped]
        public Guid AccountId
        {
            get => UserId;
            set => UserId = value;
        }

        public virtual Account Account { get; set; } = null!;
    }

    public class AccountToken : IdentityUserToken<Guid>
    {
        [NotMapped]
        public Guid AccountId
        {
            get => UserId;
            set => UserId = value;
        }

        public virtual Account Account { get; set; } = null!;
    }
}
