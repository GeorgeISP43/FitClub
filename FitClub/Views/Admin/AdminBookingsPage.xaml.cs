using FitClub.Models;
using FitClub.Services;
using System.Windows;
using System.Windows.Controls;

namespace FitClub.Views.Admin
{
    public partial class AdminBookingsPage : Page
    {
        public AdminBookingsPage()
        {
            InitializeComponent();
            _ = LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                var bookings = await SupabaseService.Client.From<Booking>().Get();
                var users = await SupabaseService.Client.From<User>().Get();
                await SupabaseService.RefreshSchedulesAsync();

                var schedules = SupabaseService.Schedules;
                var classes = SupabaseService.Classes;

                var displayList = bookings.Models.Select(b =>
                {
                    var user = users.Models.FirstOrDefault(u => u.Id == b.UserId);
                    var schedule = schedules.FirstOrDefault(s => s.Id == b.ScheduleId);
                    var cls = classes.FirstOrDefault(c => c.Id == schedule?.ClassId);

                    // Показываем только Фамилию и Имя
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
                        b.Id,
                        ShortName = shortName,
                        Login = user?.Login ?? "—",
                        ClassName = cls?.Name ?? "—",
                        StartTime = schedule?.StartTime.ToString("d MMM yyyy, HH:mm",
                            new System.Globalization.CultureInfo("ru-RU")) ?? "—",
                        Price = b.Price == 0 ? "Абонемент" : b.Price + " ₽"
                    };
                }).ToList();

                BookingsList.ItemsSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async void CancelBooking_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string id = btn.Tag?.ToString() ?? "";

            var result = MessageBox.Show("Отменить запись клиента?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await SupabaseService.Client
                    .From<Booking>()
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