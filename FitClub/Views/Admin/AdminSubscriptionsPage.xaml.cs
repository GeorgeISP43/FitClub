using FitClub.Models;
using FitClub.Services;
using System.Windows;
using System.Windows.Controls;

namespace FitClub.Views.Admin
{
    public partial class AdminSubscriptionsPage : Page
    {
        public AdminSubscriptionsPage()
        {
            InitializeComponent();
            _ = LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                var subs = await SupabaseService.Client.From<Subscription>().Get();
                var users = await SupabaseService.Client.From<User>().Get();

                var displayList = subs.Models
                    .Where(s => s.ExpiresAt > DateTime.Now)
                    .Select(s =>
                    {
                        var user = users.Models.FirstOrDefault(u => u.Id == s.UserId);

                        string shortName = "—";
                        if (user != null)
                        {
                            var parts = user.FullName.Split(' ');
                            shortName = parts.Length >= 2
                                ? parts[0] + " " + parts[1]
                                : user.FullName;
                        }

                        return new
                        {
                            s.Id,
                            ShortName = shortName,
                            s.Type,
                            Period = s.BookedAt.ToString("d MMM") + " — " +
                                     s.ExpiresAt.ToString("d MMM yyyy"),
                            Price = s.Price.ToString("N0") + " ₽"
                        };
                    }).ToList();

                SubsList.ItemsSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async void CancelSub_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string id = btn.Tag?.ToString() ?? "";

            var result = MessageBox.Show("Аннулировать абонемент клиента?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await SupabaseService.Client
                    .From<Subscription>()
                    .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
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