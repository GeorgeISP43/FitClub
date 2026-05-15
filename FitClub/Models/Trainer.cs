using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace FitClub.Models
{
    [Table("trainers")]
    public class Trainer : BaseModel
    {
        [PrimaryKey("id")]
        public string Id { get; set; } = "";

        [Column("full_name")]
        public string FullName { get; set; } = "";

        [Column("specialization")]
        public string Specialization { get; set; } = "";

        [Column("bio")]
        public string Bio { get; set; } = "";
    }
}