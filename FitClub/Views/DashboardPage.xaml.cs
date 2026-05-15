using FitClub.Models;
using FitClub.Services;
using System.Windows.Controls;

namespace FitClub.Views
{
    public partial class DashboardPage : Page
    {
        private User _currentUser;

        public DashboardPage(User user)
        {
            InitializeComponent();
            _currentUser = user;

            var nameParts = user.FullName.Split(' ');
            string firstName = nameParts.Length > 1 ? nameParts[1] : nameParts[0];
            WelcomeText.Text = $"Добро пожаловать, {firstName}!";

            DateText.Text = DateTime.Now.ToString("dddd, d MMMM yyyy",
                new System.Globalization.CultureInfo("ru-RU"));
            LoadDataAsync();
        }

        private async void LoadDataAsync()
        {
            try
            {
                var bookings = await SupabaseService.Client
                    .From<Booking>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                BookingsCount.Text = bookings.Models.Count.ToString();

                var subs = await SupabaseService.Client
                    .From<Subscription>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                var activeSub = subs.Models
                    .Where(s => s.ExpiresAt > DateTime.Now)
                    .OrderByDescending(s => s.ExpiresAt)
                    .FirstOrDefault();

                if (activeSub != null)
                {
                    SubscriptionDate.Text = activeSub.ExpiresAt.ToString("d MMMM yyyy",
                        new System.Globalization.CultureInfo("ru-RU"));
                    int days = (activeSub.ExpiresAt - DateTime.Now).Days;
                    SubscriptionStatus.Text = $"Активен · {days} дней";
                }
                else
                {
                    SubscriptionDate.Text = "Нет абонемента";
                    SubscriptionStatus.Text = "";
                }

                var metrics = await SupabaseService.Client
                    .From<BodyMetric>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                var sorted = metrics.Models.OrderByDescending(m => m.RecordedAt).ToList();
                if (sorted.Count > 0)
                {
                    LastWeight.Text = $"{sorted[0].WeightKg} кг";
                    if (sorted.Count > 1)
                    {
                        double diff = sorted[0].WeightKg - sorted[1].WeightKg;
                        WeightChange.Text = diff < 0 ? $"↓ {Math.Abs(diff):F1} кг" : $"↑ {diff:F1} кг";
                    }
                }

                var schedules = await SupabaseService.Client.From<Schedule>().Get();
                var classes = await SupabaseService.Client.From<Class>().Get();
                var trainers = await SupabaseService.Client.From<Trainer>().Get();

                var displayList = bookings.Models.Take(5).Select(b =>
                {
                    var schedule = schedules.Models.FirstOrDefault(s => s.Id == b.ScheduleId);
                    var cls = classes.Models.FirstOrDefault(c => c.Id == schedule?.ClassId);
                    var trainer = trainers.Models.FirstOrDefault(t => t.Id == cls?.TrainerId);

                    return new
                    {
                        ClassName = cls?.Name ?? "—",
                        TrainerName = trainer?.FullName ?? "—",
                        BookedAt = b.BookedAt.ToString("d MMM, HH:mm",
                            new System.Globalization.CultureInfo("ru-RU")),
                        Price = $"{b.Price} ₽"
                    };
                }).ToList();

                BookingsList.ItemsSource = displayList;
            }
            catch { }
        }
    }
}