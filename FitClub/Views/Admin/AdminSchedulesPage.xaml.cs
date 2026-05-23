using FitClub.Models;
using FitClub.Services;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace FitClub.Views.Admin
{
    public partial class AdminSchedulesPage : Page
    {
        private List<Class> _classes = new();

        public AdminSchedulesPage()
        {
            InitializeComponent();
            MonthCombo.SelectedIndex = DateTime.Now.Month - 1;
            UpdateDays();
            HourCombo.SelectedIndex = 2;
            DurationCombo.SelectedIndex = 2;
            MonthCombo.SelectionChanged += MonthCombo_SelectionChanged;
            _ = LoadData();
        }

        private void UpdateDays()
        {
            int month = MonthCombo.SelectedIndex + 1;
            int year = DateTime.Now.Year;
            int daysInMonth = DateTime.DaysInMonth(year, month);

            int selectedDay = DayCombo.SelectedIndex + 1;
            DayCombo.ItemsSource = Enumerable.Range(1, daysInMonth).ToList();

            if (selectedDay > daysInMonth)
                DayCombo.SelectedIndex = daysInMonth - 1;
            else
                DayCombo.SelectedIndex = Math.Max(0, selectedDay - 1);
        }

        private void MonthCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDays();
        }

        private async Task LoadData()
        {
            try
            {
                _classes = SupabaseService.Classes;
                ClassCombo.ItemsSource = _classes.Select(c => c.Name).ToList();
                if (_classes.Count > 0) ClassCombo.SelectedIndex = 0;

                await SupabaseService.RefreshSchedulesAsync();

                var displayList = SupabaseService.Schedules.Select(s => new
                {
                    s.Id,
                    ClassName = _classes.FirstOrDefault(c => c.Id == s.ClassId)?.Name ?? "—",
                    StartTime = s.StartTime.ToString("d MMMM yyyy, HH:mm",
                        new CultureInfo("ru-RU")),
                    Duration = s.DurationMin + " мин",
                    Spots = s.CurrentCount + "/" + s.MaxCount + " чел."
                }).OrderBy(s => s.StartTime).ToList();

                SchedulesList.ItemsSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void AddSchedule_Click(object sender, RoutedEventArgs e)
        {
            AddForm.Visibility = AddForm.Visibility == Visibility.Collapsed
                ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void SaveSchedule_Click(object sender, RoutedEventArgs e)
        {
            FormError.Text = "";

            if (ClassCombo.SelectedIndex < 0)
            { FormError.Text = "Выберите занятие!"; return; }

            if (DayCombo.SelectedIndex < 0 || MonthCombo.SelectedIndex < 0)
            { FormError.Text = "Выберите дату!"; return; }

            if (HourCombo.SelectedIndex < 0)
            { FormError.Text = "Выберите время!"; return; }

            if (DurationCombo.SelectedIndex < 0)
            { FormError.Text = "Выберите длительность!"; return; }

            try
            {
                int day = (int)DayCombo.SelectedItem;
                int month = MonthCombo.SelectedIndex + 1;
                int year = DateTime.Now.Year;
                int hour = HourCombo.SelectedIndex + 8;

                if (month < DateTime.Now.Month ||
                    (month == DateTime.Now.Month && day < DateTime.Now.Day))
                    year++;

                var startTime = new DateTime(year, month, day, hour, 0, 0);

                int duration = DurationCombo.SelectedIndex switch
                {
                    0 => 30,
                    1 => 45,
                    2 => 60,
                    3 => 90,
                    4 => 120,
                    _ => 60
                };

                var selectedClass = _classes[ClassCombo.SelectedIndex];
                var schedule = new Schedule
                {
                    ClassId = selectedClass.Id,
                    StartTime = startTime,
                    DurationMin = duration
                };

                await SupabaseService.Client.From<Schedule>().Insert(schedule);
                AddForm.Visibility = Visibility.Collapsed;
                await LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async void DeleteSchedule_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string id = btn.Tag?.ToString() ?? "";

            var result = MessageBox.Show("Удалить слот расписания? Все записи на это занятие также будут удалены.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                // Сначала удаляем все записи на это расписание
                await SupabaseService.Client
                    .From<Booking>()
                    .Filter("schedule_id", Supabase.Postgrest.Constants.Operator.Equals, id)
                    .Delete();

                // Потом удаляем само расписание
                await SupabaseService.Client
                    .From<Schedule>()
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