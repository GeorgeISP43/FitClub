using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace FitClub.Models
{
    [Table("classes")]
    public class Class : BaseModel
    {
        [PrimaryKey("id")]
        public string Id { get; set; } = "";

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("description")]
        public string Description { get; set; } = "";

        [Column("trainer_id")]
        public string TrainerId { get; set; } = "";

        [Column("price")]
        public double Price { get; set; }

        [Column("duration_min")]
        public int DurationMin { get; set; }
    }
}