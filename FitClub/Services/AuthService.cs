using Constants = Supabase.Postgrest.Constants;
using FitClub.Models;
using User = FitClub.Models.User;

namespace FitClub.Services
{
    public static class AuthService
    {
        public static async Task<User?> LoginAsync(string login, string password)
        {
            try
            {
                var response = await SupabaseService.Client
                    .From<User>()
                    .Filter("login", Constants.Operator.Equals, login)
                    .Get();

                var user = response.Models.FirstOrDefault();
                if (user == null) return null;

                bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
                return valid ? user : null;
            }
            catch
            {
                return null;
            }
        }

        public static async Task<(bool success, string error)> RegisterAsync(
            string login, string password, string fullName, string email)
        {
            try
            {
                var response = await SupabaseService.Client
                    .From<User>()
                    .Filter("login", Constants.Operator.Equals, login)
                    .Get();

                if (response.Models.Count > 0)
                    return (false, "Пользователь с таким логином уже существует!");

                string hash = BCrypt.Net.BCrypt.HashPassword(password, 10);

                var newUser = new User
                {
                    Login = login.ToLower(),
                    PasswordHash = hash,
                    FullName = fullName,
                    Email = email,
                    Role = "client"
                };

                await SupabaseService.Client.From<User>().Insert(newUser);
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, "Ошибка: " + ex.Message);
            }
        }

        public static async Task<User?> FindByEmailAsync(string email)
        {
            try
            {
                var response = await SupabaseService.Client
                    .From<User>()
                    .Filter("email", Constants.Operator.Equals, email)
                    .Get();

                return response.Models.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        public static async Task<bool> UpdatePasswordAsync(string userId, string newPassword)
        {
            try
            {
                string hash = BCrypt.Net.BCrypt.HashPassword(newPassword, 10);

                await SupabaseService.Client
                    .From<User>()
                    .Filter("id", Constants.Operator.Equals, userId)
                    .Set(u => u.PasswordHash, hash)
                    .Update();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}