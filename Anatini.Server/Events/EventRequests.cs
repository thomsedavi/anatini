using System.ComponentModel.DataAnnotations;
using Anatini.Server.Enums;
using Anatini.Server.Utils;

namespace Anatini.Server.Events
{
    public class CreateEvent
    {
        [MaxLength(256)]
        public required string Title { get; set; }

        [Handle(nullable: true), MaxLength(256)]
        public string? Handle { get; set; }

        [EnumDataType(typeof(Visibility))]
        public required Visibility Visibility { get; set; }

        [Display(Name = "Starts At (NZ)")]
        public required DateTime StartsAtNz { get; set; }

        [Display(Name = "Ends At (NZ)")]
        public DateTime? EndsAtNz { get; set; }

        public TimeSpan? Duration { get; set; }

        public required string Body { get; set; }

        [EnumDataType(typeof(Status))]
        public Status? Status { get; set; }

        [RecurrenceRule]
        public string? RecurrenceRule { get; set; }

        [Display(Name = "Published At (NZ)")]
        public DateTime? PublishedAtNz { get; set; }
    }

    public class UpdateEvent
    {
        [MaxLength(256)]
        public string? Title { get; set; }

        public string? Body { get; set; }

        [Display(Name = "Starts At (NZ)")]
        public DateTime? StartsAtNz { get; set; }

        [Display(Name = "Ends At (NZ)")]
        public DateTime? EndsAtNz { get; set; }

        [EnumDataType(typeof(Visibility))]
        public Visibility? Visibility { get; set; }

        [EnumDataType(typeof(Status))]
        public Status? Status { get; set; }
    }
}
