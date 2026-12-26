using Anatini.Server.Enums;

namespace Anatini.Server.Context.Entities
{
    public class Log
    {
        public required Guid Id { get; set; }
        public Guid? AccountId { get; set; }
        public Guid? ProfileId { get; set; }
        public required EventType EventType { get; set; }
        public required string IPAddress { get; set; }
        public required string UserAgent { get; set; }
        public required DateTime CreatedAtUtc { get; set; }
        public MetaData? MetaData { get; set; }

        public virtual Account? Account { get; set; }
        public virtual Profile? Profile { get; set; }
    }

    public class MetaData
    {
    }
}
