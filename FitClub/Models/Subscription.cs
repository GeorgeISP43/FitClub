using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace FitClub.Models
{
    [Table("subscriptions")]
    public class Subscription : BaseModel
    {
        [PrimaryKey("id")]
        public string Id { get; set; } = "";

        [Column("user_id")]
        public string UserId { get; set; } = "";

        [Column("type")]
        public string Type { get; set; } = "";

        [Column("price")]
        public double Price { get; set; }

        [Column("booked_at")]
        public DateTime BookedAt { get; set; }

        [Column("expires_at")]
        public DateTime ExpiresAt { get; set; }
    }
}