using FitClub.Models;
using FitClub.Services;
using System.Windows;
using System.Windows.Controls;

namespace FitClub.Views
{
    public partial class BookingsPage : Page
    {
        private User _currentUser;

        public BookingsPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _ = LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                BookingsList.ItemsSource = null;
                EmptyText.Visibility = Visibility.Collapsed;

                var bookings = await SupabaseService.Client
                    .From<Booking>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                if (bookings.Models.Count == 0)
                {
                    EmptyText.Visibility = Visibility.Visible;
                    return;
                }

                await SupabaseService.RefreshSchedulesAsync();

                var schedules = SupabaseService.Schedules;
                var classes = SupabaseService.Classes;
                var trainers = SupabaseService.Trainers;

                var displayList = bookings.Models.Select(b =>
                {
                    var schedule = schedules.FirstOrDefault(s => s.Id == b.ScheduleId);
                    var cls = classes.FirstOrDefault(c => c.Id == schedule?.ClassId);
                    var trainer = trainers.FirstOrDefault(t => t.Id == cls?.TrainerId);

                    return new
                    {
                        b.Id,
                        ScheduleId = b.ScheduleId,
                        ClassName = cls?.Name ?? "—",
                        TrainerName = "Тренер: " + (trainer?.FullName ?? "—"),
                        StartTime = schedule?.StartTime.ToString("d MMMM yyyy, HH:mm",
                            new System.Globalization.CultureInfo("ru-RU")) ?? "—",
                        Price = b.Price == 0 ? "По абонементу 🎫" : b.Price + " ₽"
                    };
                }).ToList();

                BookingsList.ItemsSource = displayList;

                if (displayList.Count == 0)
                    EmptyText.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private async void CancelBooking_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string bookingId = btn.Tag?.ToString() ?? "";

            var result = MessageBox.Show("Отменить запись?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                // Получаем запись
                var bookings = await SupabaseService.Client
                    .From<Booking>()
                    .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, bookingId)
                    .Get();

                var booking = bookings.Models.FirstOrDefault();

                if (booking != null)
                {
                    // Уменьшаем счётчик мест
                    var schedule = SupabaseService.Schedules
                        .FirstOrDefault(s => s.Id == booking.ScheduleId);

                    if (schedule != null && schedule.CurrentCount > 0)
                    {
                        await SupabaseService.Client
                            .From<Schedule>()
                            .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, schedule.Id)
                            .Set(s => s.CurrentCount, schedule.CurrentCount - 1)
                            .Update();
                    }

                    // Удаляем запись
                    await SupabaseService.Client
                        .From<Booking>()
                        .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, bookingId)
                        .Delete();
                }

                // Обновляем список сразу
                await LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}