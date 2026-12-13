namespace Anatini.Server.Results
{
    public class AuthenticationResult
    {
        public bool? IsAuthenticated { get; set; }
        public bool? IsTrusted { get; set; }
        public Guid? UserId { get; set; }
        public string? UserHandle { get; set; }
        public string? Visibility { get; set; }
        public IEnumerable<SpaceResult>? Spaces { get; set; }
    }
}
