namespace Anatini.Server.Context.Entities.Extensions
{
    public static class ProfileImageContextExtensions
    {
        public static ProfileImage AddProfileImage(this ApplicationDbContext context, Guid profileId, string handle, string blobContainerName, string blobName, string? altText = null)
        {
            var utcNow = DateTime.UtcNow;

            var profileImage = new ProfileImage
            {
                ProfileId = profileId,
                Handle = handle,
                BlobContainerName = blobContainerName,
                BlobName = blobName,
                AltText = altText,
                CreatedAtUtc = utcNow,
                UpdatedAtUtc = utcNow
            };

            context.Add(profileImage);

            return profileImage;
        }
    }
}
