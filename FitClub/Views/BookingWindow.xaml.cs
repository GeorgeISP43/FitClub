using FitClub.Models;
using FitClub.Services;
using System.Windows;

namespace FitClub.Views
{
    public partial class BookingWindow : Window
    {
        private User _currentUser;
        private Class _selectedClass;
        private List<Schedule> _schedules = new();
        private List<Trainer> _trainers = new();
        private bool _isProcessing = false;

        public BookingWindow(User user, Class selectedClass, List<Trainer> trainers)
        {
            InitializeComponent();
            _currentUser = user;
            _selectedClass = selectedClass;
            _trainers = trainers;

            var trainer = _trainers.FirstOrDefault(t => t.Id == selectedClass.TrainerId);
            ClassTitle.Text = selectedClass.Name;
            ClassInfo.Text = $"Тренер: {trainer?.FullName ?? "—"} · {selectedClass.DurationMin} мин";
            PriceText.Text = $"{selectedClass.Price} ₽";

            _ = LoadSchedulesAsync();
        }

        private async Task LoadSchedulesAsync()
        {
            try
            {
                await SupabaseService.RefreshSchedulesAsync();

                _schedules = SupabaseService.Schedules
                    .Where(s => s.ClassId == _selectedClass.Id && s.StartTime > DateTime.Now)
                    .OrderBy(s => s.StartTime)
                    .ToList();

                var items = _schedules.Select(s =>
                {
                    string spots = s.GetIsFull()
                        ? "❌ Мест нет"
                        : $"✅ Мест: {s.GetAvailableSpots()}/{s.MaxCount}";
                    return $"{s.StartTime.ToString("d MMMM yyyy, HH:mm", new System.Globalization.CultureInfo("ru-RU"))} — {spots}";
                }).ToList();

                ScheduleCombo.ItemsSource = items;

                if (_schedules.Count > 0)
                    ScheduleCombo.SelectedIndex = 0;
                else
                    ScheduleCombo.ItemsSource = new List<string> { "Нет доступных расписаний" };
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка загрузки: " + ex.Message;
            }
        }

        private async void ConfirmBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing) return;
            _isProcessing = true;

            var confirmBtn = (System.Windows.Controls.Button)sender;
            confirmBtn.IsEnabled = false;
            confirmBtn.Content = "Записываем...";

            try
            {
                if (ScheduleCombo.SelectedIndex < 0 || _schedules.Count == 0)
                {
                    ErrorText.Text = "Выберите дату и время!";
                    return;
                }

                await SupabaseService.RefreshSchedulesAsync();

                var selectedSchedule = SupabaseService.Schedules
                    .FirstOrDefault(s => s.Id == _schedules[ScheduleCombo.SelectedIndex].Id);

                if (selectedSchedule == null)
                {
                    ErrorText.Text = "Расписание не найдено!";
                    return;
                }

                if (selectedSchedule.GetIsFull())
                {
                    ErrorText.Text = "Мест нет! Выберите другое время.";
                    await LoadSchedulesAsync();
                    return;
                }

                var existing = await SupabaseService.Client
                    .From<Booking>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                if (existing.Models.Count >= 3)
                {
                    ErrorText.Text = "Максимум 3 активные записи!";
                    return;
                }

                var duplicate = existing.Models
                    .FirstOrDefault(b => b.ScheduleId == selectedSchedule.Id);

                if (duplicate != null)
                {
                    ErrorText.Text = "Вы уже записаны на это занятие!";
                    return;
                }

                var subs = await SupabaseService.Client
                    .From<Subscription>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                bool hasSubscription = subs.Models.Any(s => s.ExpiresAt > DateTime.Now);
                double price = hasSubscription ? 0 : _selectedClass.Price;

                var booking = new Booking
                {
                    UserId = _currentUser.Id,
                    ScheduleId = selectedSchedule.Id,
                    BookedAt = DateTime.Now,
                    Price = price
                };

                await SupabaseService.Client.From<Booking>().Insert(booking);

                await SupabaseService.Client
                    .From<Schedule>()
                    .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, selectedSchedule.Id)
                    .Set(s => s.CurrentCount, selectedSchedule.CurrentCount + 1)
                    .Update();

                string msg = hasSubscription
                    ? "Вы записаны! Занятие входит в абонемент 🎫"
                    : $"Вы записаны! Стоимость: {price} ₽";

                MessageBox.Show(msg, "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка записи: " + ex.Message;
            }
            finally
            {
                _isProcessing = false;
                confirmBtn.IsEnabled = true;
                confirmBtn.Content = "Записаться";
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}