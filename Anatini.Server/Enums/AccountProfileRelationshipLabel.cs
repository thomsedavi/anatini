namespace Anatini.Server.Enums
{
    [Flags]
    public enum AccountProfileRelationshipLabel
    {
        None = 0,
        IsOwned = 1,
        IsTrusted = 2,
        IsFollowed = 4,
        IsHidden = 8
    }
}
