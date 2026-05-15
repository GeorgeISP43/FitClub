using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace FitClub.Models
{
    [Table("users")]
    public class User : BaseModel
    {
        [PrimaryKey("id")]
        public string Id { get; set; } = "";

        [Column("login")]
        public string Login { get; set; } = "";

        [Column("password_hash")]
        public string PasswordHash { get; set; } = "";

        [Column("full_name")]
        public string FullName { get; set; } = "";

        [Column("email")]
        public string Email { get; set; } = "";

        [Column("role")]
        public string Role { get; set; } = "client";

        public bool GetIsAdmin() => Role == "admin";
    }
}