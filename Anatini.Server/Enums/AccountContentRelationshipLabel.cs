namespace Anatini.Server.Enums
{
    [Flags]
    public enum AccountContentRelationshipLabel
    {
        None = 0,
        IsLiked = 1,
        IsBookmarked = 2,
        IsCollected = 4,
        IsHidden = 8
    }
}
