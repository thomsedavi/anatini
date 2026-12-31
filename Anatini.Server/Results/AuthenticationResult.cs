namespace Anatini.Server.Results
{
    public class AuthenticationResult
    {
        public bool? IsAuthenticated { get; set; }
        public bool? IsTrusted { get; set; }
        public Guid? AccountId { get; set; }
        public ProfileSummaryResult? ActiveProfile { get; set; }
        public IEnumerable<ProfileSummaryResult>? Profiles { get; set; }
    }
}
