using Anatini.Server.Enums;

namespace Anatini.Server.Context.Entities.Extensions
{
    public static class WorkContextExtensions
    {
        public static Work AddProfileWorkAsync(this ApplicationDbContext context, string title, string body, Visibility visibility, Guid profileId, Status status, DateTime utcNow, string? handle = null)
        {
            var workId = Guid.CreateVersion7();

            var work = new Work
            {
                Id = workId,
                ProfileId = profileId,
                Type = ContentType.Work,
                Handle = handle ?? workId.ToString(),
                Title = title,
                Body = body,
                Visibility = visibility,
                Status = status,
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                TimeZoneId = "Pacific/Auckland",
                CreatedAtUtc = utcNow,
                UpdatedAtUtc = utcNow
            };

            context.Add(work);

            return work;
        }
    }
}
