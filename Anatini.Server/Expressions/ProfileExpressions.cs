using System.Linq.Expressions;
using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;

namespace Anatini.Server.Expressions
{
    public static class ProfileExpressions
    {
        public static Expression<Func<IProfile, bool>> ProfileIsVisibleToPublic<IProfile>() where IProfile : Profile => profile => profile.Visibility == Visibility.Public;

        public static Expression<Func<IProfile, bool>> ProfileIsVisibleToUntrustedAccount<IProfile>(Guid requesterAccountId) where IProfile : Profile => profile => profile.Visibility == Visibility.Public || profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);

        public static Expression<Func<IProfile, bool>> ProfileIsVisibleToTrustedAccount<IProfile>(Guid requesterAccountId) where IProfile : Profile => profile => profile.Visibility != Visibility.Private || profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);

        public static Expression<Func<IProfile, bool>> ProfileIsOwnedByAccount<IProfile>(Guid accountId) where IProfile : Profile => profile => profile.ReceivedAccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == accountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsOwned);
    }
}
