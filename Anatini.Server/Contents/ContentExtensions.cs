using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Utils;

namespace Anatini.Server.Contents
{
    public static class ContentExtensions
    {
        public static IQueryable<T> ApplyContentsFilters<T>(this IQueryable<T> contentsQueryable, Guid sourceUserId, ContentsQuery contentsQuery, Guid? contentsUserId = null, Guid? contentsSpaceId = null) where T : Content
        {
            if (contentsUserId.HasValue)
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserId == contentsUserId.Value);
            }
            else if (contentsSpaceId.HasValue)
            {
                contentsQueryable = contentsQueryable.Where(workd => workd.SpaceId == contentsSpaceId.Value);
            }

            if (contentsQuery.Bookmarked == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsBookmarked));
            }
            else if (contentsQuery.Bookmarked == "hide")
            {
                contentsQueryable = contentsQueryable.Where(work => !work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsBookmarked));
            }

            if (contentsQuery.Liked == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsLiked));
            }
            else if (contentsQuery.Liked == "hide")
            {
                contentsQueryable = contentsQueryable.Where(work => !work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsLiked));
            }

            if (contentsQuery.Hidden == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsHidden));
            }
            else if (contentsQuery.Hidden != "show")
            {
                contentsQueryable = contentsQueryable.Where(work => !work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsHidden));
            }

            if (contentsQuery.Collected == "only")
            {
                contentsQueryable = contentsQueryable.Where(work => work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsCollected));
            }
            else if (contentsQuery.Collected == "hide")
            {
                contentsQueryable = contentsQueryable.Where(work => !work.UserRelationships.Any(userContentRelationship => userContentRelationship.SourceUserId == sourceUserId && userContentRelationship.Label == UserContentRelationshipLabel.IsCollected));
            }

            if (contentsQuery.OwnerFollowed == "only")
            {
                // TODO handle when owner is space
                contentsQueryable = contentsQueryable.Where(work => work.User != null && work.User.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId && userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed));
            }
            else if (contentsQuery.OwnerFollowed == "hide")
            {
                // TODO handle when owner is space
                contentsQueryable = contentsQueryable.Where(work => work.User != null && !work.User.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId && userUserRelationship.Label == UserUserRelationshipLabel.IsFollowed));
            }

            if (contentsQuery.OwnerHidden == "only")
            {
                // TODO handle when owner is space
                contentsQueryable = contentsQueryable.Where(work => work.User != null && work.User.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId && userUserRelationship.Label == UserUserRelationshipLabel.IsHidden));
            }
            else if (contentsQuery.OwnerHidden != "show")
            {
                // TODO handle when owner is space
                contentsQueryable = contentsQueryable.Where(work => work.User != null && !work.User.ReceivedUserRelationships.Any(userUserRelationship => userUserRelationship.SourceUserId == sourceUserId && userUserRelationship.Label == UserUserRelationshipLabel.IsHidden));
            }

            return contentsQueryable;
        }
    }
}
