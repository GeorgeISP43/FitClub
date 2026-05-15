using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace FitClub.Models
{
    [Table("schedules")]
    public class Schedule : BaseModel
    {
        [PrimaryKey("id")]
        public string Id { get; set; } = "";

        [Column("class_id")]
        public string ClassId { get; set; } = "";

        [Column("start_time")]
        public DateTime StartTime { get; set; }

        [Column("duration_min")]
        public int DurationMin { get; set; }

        [Column("current_count")]
        public int CurrentCount { get; set; }

        [Column("max_count")]
        public int MaxCount { get; set; } = 7;

        public bool GetIsFull() => CurrentCount >= MaxCount;
        public int GetAvailableSpots() => MaxCount - CurrentCount;
    }
}