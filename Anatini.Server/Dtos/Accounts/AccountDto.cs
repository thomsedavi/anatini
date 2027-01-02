using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Dtos.Profiles;
using Anatini.Server.Enums;
using Anatini.Server.Expressions;

namespace Anatini.Server.Dtos.Accounts
{
    public class AccountDto : IProjectable<Account, AccountDto>
    {
        public required Guid Id { get; set; }
        public required ICollection<AccountProfileRelationshipDto> GivenProfileRelationships { get; set; }

        public static Expression<Func<Account, AccountDto>> Projection =>
            account => new AccountDto
            {
                Id = account.Id,
                GivenProfileRelationships = account.GivenProfileRelationships
                    .Select(accountProfileRelationship => new AccountProfileRelationshipDto
                    {
                        Label = accountProfileRelationship.Label,
                        TargetProfile = new ProfileSummaryDto
                        {
                            Id = accountProfileRelationship.TargetProfile.Id,
                            Type = accountProfileRelationship.TargetProfile.Type,
                            Handle = accountProfileRelationship.TargetProfile.Handle,
                            Name = accountProfileRelationship.TargetProfile.Name,
                            Visibility = accountProfileRelationship.TargetProfile.Visibility
                        }
                    })
                    .ToList()
            };

        public static Expression<Func<Account, AccountDto>> ProjectionWithRelationships(Guid sourceAccountId, Guid sourceProfileId) =>
            account => new AccountDto
            {
                Id = account.Id,
                GivenProfileRelationships = account.GivenProfileRelationships
                    .Where(accountProfileRelationship => accountProfileRelationship.SourceAccountId == sourceAccountId)
                    .Select(accountProfileRelationship => new AccountProfileRelationshipDto
                    {
                        Label = accountProfileRelationship.Label,
                        TargetProfile = new ProfileSummaryDto
                        {
                            Id = accountProfileRelationship.TargetProfile.Id,
                            Type = accountProfileRelationship.TargetProfile.Type,
                            Handle = accountProfileRelationship.TargetProfile.Handle,
                            Name = accountProfileRelationship.TargetProfile.Name,
                            Visibility = accountProfileRelationship.TargetProfile.Visibility,
                            ReceivedProfileRelationships = accountProfileRelationship.TargetProfile.ReceivedProfileRelationships
                                .Where(profileProfileRelationship => profileProfileRelationship.SourceProfileId == sourceProfileId)
                                .Select(profileProfileRelationship => new ProfileProfileRelationshipSummaryDto
                                {
                                    Label = profileProfileRelationship.Label
                                })
                                .ToList()
                        }
                    })
                    .ToList()
            };
    }

    public class AccountProfileRelationshipDto
    {
        public required AccountProfileRelationshipLabel Label { get; set; }
        public required ProfileSummaryDto TargetProfile { get; set; }
    }

    public class AccountProfileRelationshipSummaryDto
    {
        public required AccountProfileRelationshipLabel Label { get; set; }
    }
}
