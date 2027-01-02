using Anatini.Server.Context.Entities;
using Anatini.Server.Enums;
using Anatini.Server.Utils;

namespace Anatini.Server.Contents
{
    public static class ContentExtensions
    {
        public static IQueryable<T> ApplyContentsFilters<T>(this IQueryable<T> contentsQueryable, Guid requesterProfileId, ContentsQuery contentsQuery, Guid? contentsProfileId = null) where T : Content
        {
            if (contentsProfileId.HasValue)
            {
                contentsQueryable = contentsQueryable.Where(content => content.ProfileId == contentsProfileId.Value);
            }

            if (contentsQuery.Bookmarked == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == ProfileContentRelationshipLabel.IsBookmarked));
            }
            else if (contentsQuery.Bookmarked == "hide")
            {
                contentsQueryable = contentsQueryable.Where(content => !content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == ProfileContentRelationshipLabel.IsBookmarked));
            }

            if (contentsQuery.Liked == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == ProfileContentRelationshipLabel.IsLiked));
            }
            else if (contentsQuery.Liked == "hide")
            {
                contentsQueryable = contentsQueryable.Where(content => !content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == ProfileContentRelationshipLabel.IsLiked));
            }

            if (contentsQuery.Hidden == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == ProfileContentRelationshipLabel.IsHidden));
            }
            else if (contentsQuery.Hidden != "show")
            {
                contentsQueryable = contentsQueryable.Where(content => !content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == ProfileContentRelationshipLabel.IsHidden));
            }

            if (contentsQuery.Collected == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == ProfileContentRelationshipLabel.IsCollected));
            }
            else if (contentsQuery.Collected == "hide")
            {
                contentsQueryable = contentsQueryable.Where(content => !content.ReceivedProfileRelationships.Any(profileContentRelationship => profileContentRelationship.SourceProfileId == requesterProfileId && profileContentRelationship.Label == ProfileContentRelationshipLabel.IsCollected));
            }

            if (contentsQuery.ProfileFollowed == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile != null && content.Profile.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.SourceProfileId == requesterProfileId && profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsFollowed));
            }
            else if (contentsQuery.ProfileFollowed == "hide")
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile != null && !content.Profile.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.SourceProfileId == requesterProfileId && profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsFollowed));
            }

            if (contentsQuery.ProfileHidden == "only")
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile != null && content.Profile.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.SourceProfileId == requesterProfileId && profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsHidden));
            }
            else if (contentsQuery.ProfileHidden != "show")
            {
                contentsQueryable = contentsQueryable.Where(content => content.Profile != null && !content.Profile.ReceivedProfileRelationships.Any(profileProfileRelationship => profileProfileRelationship.SourceProfileId == requesterProfileId && profileProfileRelationship.Label == ProfileProfileRelationshipLabel.IsHidden));
            }

            return contentsQueryable;
        }
    }
}
