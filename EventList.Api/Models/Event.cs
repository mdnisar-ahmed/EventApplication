using System.ComponentModel.DataAnnotations;

namespace EventList.Api.Models
{
    public class Event
    {
        public int Id { get; set; }
        [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
        [MaxLength(2000)] public string? Description { get; set; }
        [MaxLength(200)] public string? Location { get; set; }
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset EndTime { get; set; }
        public int? Capacity { get; set; }
        public string? CreatedByUserId { get; set; }
    }
}
