using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Utils;

namespace Anatini.Server.Contents
{
    public static class ContentExtensions
    {
        public static IQueryable<T> ApplyContentsFilters<T>(this IQueryable<T> contentsQueryable, Guid requesterAccountId, ContentsQuery contentsQuery, Guid? contentsProfileId = null) where T : Content
        {
            if (contentsProfileId.HasValue)
            {
                contentsQueryable = contentsQueryable.Where(content => content.ProfileId == contentsProfileId.Value);
            }

            if (contentsQuery.Bookmarked == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountContentRelationshipLabel.IsBookmarked));
            }
            else if (contentsQuery.Bookmarked == "hide")
            {
                contentsQueryable = contentsQueryable.Where(content => !content.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountContentRelationshipLabel.IsBookmarked));
            }

            if (contentsQuery.Liked == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountContentRelationshipLabel.IsLiked));
            }
            else if (contentsQuery.Liked == "hide")
            {
                contentsQueryable = contentsQueryable.Where(content => !content.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountContentRelationshipLabel.IsLiked));
            }

            if (contentsQuery.Hidden == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountContentRelationshipLabel.IsHidden));
            }
            else if (contentsQuery.Hidden != "show")
            {
                contentsQueryable = contentsQueryable.Where(content => !content.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountContentRelationshipLabel.IsHidden));
            }

            if (contentsQuery.Collected == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountContentRelationshipLabel.IsCollected));
            }
            else if (contentsQuery.Collected == "hide")
            {
                contentsQueryable = contentsQueryable.Where(content => !content.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountContentRelationshipLabel.IsCollected));
            }

            if (contentsQuery.ProfileFollowed == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile != null && content.Profile.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsFollowed));
            }
            else if (contentsQuery.ProfileFollowed == "hide")
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile != null && !content.Profile.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsFollowed));
            }

            if (contentsQuery.ProfileHidden == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile != null && content.Profile.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsHidden));
            }
            else if (contentsQuery.ProfileHidden != "show")
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile != null && !content.Profile.AccountRelationships.Any(accountProfileRelationship => accountProfileRelationship.SourceAccountId == requesterAccountId && accountProfileRelationship.Label == AccountProfileRelationshipLabel.IsHidden));
            }

            return contentsQueryable;
        }
    }
}
