using FitClub.Models;
using FitClub.Services;
using System.Windows;
using System.Windows.Controls;

namespace FitClub.Views.Admin
{
    public partial class AdminUsersPage : Page
    {
        public AdminUsersPage()
        {
            InitializeComponent();
            _ = LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                var result = await SupabaseService.Client.From<User>().Get();

                var displayList = result.Models.Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Login,
                    u.Email,
                    u.Role,
                    IsAdmin = u.GetIsAdmin(),
                    RoleText = u.GetIsAdmin() ? "Админ" : "Клиент"
                }).ToList();

                UsersList.ItemsSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string userId = btn.Tag?.ToString() ?? "";

            var result = MessageBox.Show("Удалить пользователя?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await SupabaseService.Client
                    .From<User>()
                    .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, userId)
                    .Delete();

                await LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}