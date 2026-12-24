namespace Anatini.Server.Enums
{
    [Flags]
    public enum UserSpaceRelationshipLabel
    {
        None = 0,
        IsOwned = 1,
        IsFollowed = 2,
        IsHidden = 4
    }
}
