using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace FitClub.Models
{
    [Table("bookings")]
    public class Booking : BaseModel
    {
        [PrimaryKey("id")]
        public string Id { get; set; } = "";

        [Column("user_id")]
        public string UserId { get; set; } = "";

        [Column("schedule_id")]
        public string ScheduleId { get; set; } = "";

        [Column("booked_at")]
        public DateTime BookedAt { get; set; }

        [Column("price")]
        public double Price { get; set; }
    }
}