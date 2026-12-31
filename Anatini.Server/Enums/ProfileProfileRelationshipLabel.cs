namespace Anatini.Server.Enums
{
    [Flags]
    public enum ProfileProfileRelationshipLabel
    {
        None = 0,
        IsTrusted = 1,
        IsFollowed = 2,
        IsHidden = 4
    }
}
