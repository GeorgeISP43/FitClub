using FitClub.Models;
using FitClub.Services;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FitClub.Views
{
    public partial class AutoBookingWindow : Window
    {
        private User _currentUser;
        private Class? _recommendedClass;
        private Schedule? _recommendedSchedule;
        private bool _isProcessing = false;

        public AutoBookingWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            GenderCombo.SelectedIndex = 0;
            GoalCombo.SelectedIndex = 0;
            TimeCombo.SelectedIndex = 0;
        }

        private void Number_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9]+$");
        }

        private async void FindBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing) return;
            _isProcessing = true;

            var findBtn = (Button)sender;
            findBtn.IsEnabled = false;
            findBtn.Content = "Подбираем...";

            ErrorText.Text = "";
            ResultBorder.Visibility = Visibility.Collapsed;
            ConfirmBtn.Visibility = Visibility.Collapsed;

            try
            {
                if (!int.TryParse(AgeBox.Text, out int age) || age < 5 || age > 100)
                { ErrorText.Text = "Введите корректный возраст!"; return; }

                if (age < 16)
                { ErrorText.Text = "Запись доступна только с 16 лет!"; return; }

                if (!double.TryParse(WeightBox.Text, out double weight) || weight < 20 || weight > 300)
                { ErrorText.Text = "Введите корректный вес!"; return; }

                bool hasHypertension = ChkHypertension.IsChecked == true;
                bool hasDiabetes = ChkDiabetes.IsChecked == true;
                bool hasJoints = ChkJoints.IsChecked == true;
                bool hasHeart = ChkHeart.IsChecked == true;
                bool hasOsteochondrosis = ChkOsteochondrosis.IsChecked == true;
                bool hasObesity = ChkObesity.IsChecked == true;
                bool hasAsthma = ChkAsthma.IsChecked == true;
                bool hasMyopia = ChkMyopia.IsChecked == true;
                bool hasGlaucoma = ChkGlaucoma.IsChecked == true;
                bool hasRetina = ChkRetina.IsChecked == true;
                int goal = GoalCombo.SelectedIndex;
                int timeSlot = TimeCombo.SelectedIndex;

                string recommendedClassName = GetRecommendedClass(
                    age, weight, hasHypertension, hasDiabetes, hasJoints,
                    hasHeart, hasOsteochondrosis, hasObesity, hasAsthma,
                    hasMyopia, hasGlaucoma, hasRetina, goal);

                _recommendedClass = SupabaseService.Classes
                    .FirstOrDefault(c => c.Name == recommendedClassName);

                if (_recommendedClass == null)
                { ErrorText.Text = "Подходящее занятие не найдено."; return; }

                await SupabaseService.RefreshSchedulesAsync();

                _recommendedSchedule = SupabaseService.Schedules
                    .Where(s => s.ClassId == _recommendedClass.Id
                        && s.StartTime > DateTime.Now
                        && !s.GetIsFull()
                        && IsInTimeSlot(s.StartTime.Hour, timeSlot))
                    .OrderBy(s => s.StartTime)
                    .FirstOrDefault();

                if (_recommendedSchedule == null)
                {
                    _recommendedSchedule = SupabaseService.Schedules
                        .Where(s => s.ClassId == _recommendedClass.Id
                            && s.StartTime > DateTime.Now
                            && !s.GetIsFull())
                        .OrderBy(s => s.StartTime)
                        .FirstOrDefault();
                }

                if (_recommendedSchedule == null)
                { ErrorText.Text = $"На «{recommendedClassName}» нет свободных мест."; return; }

                var trainer = SupabaseService.Trainers
                    .FirstOrDefault(t => t.Id == _recommendedClass.TrainerId);

                var subs = await SupabaseService.Client
                    .From<Subscription>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                bool hasSubscription = subs.Models.Any(s => s.ExpiresAt > DateTime.Now);
                double price = hasSubscription ? 0 : _recommendedClass.Price;

                ResultClassName.Text = _recommendedClass.Name;
                ResultTrainer.Text = $"Тренер: {trainer?.FullName ?? "—"}";
                ResultTime.Text = _recommendedSchedule.StartTime.ToString(
                    "d MMMM yyyy, HH:mm", new System.Globalization.CultureInfo("ru-RU"));
                ResultPrice.Text = hasSubscription ? "Бесплатно по абонементу 🎫" : $"{price} ₽";

                ResultBorder.Visibility = Visibility.Visible;
                ConfirmBtn.Visibility = Visibility.Visible;
            }
            finally
            {
                _isProcessing = false;
                findBtn.IsEnabled = true;
                findBtn.Content = "Подобрать занятие";
            }
        }

        private string GetRecommendedClass(int age, double weight,
            bool hypertension, bool diabetes, bool joints, bool heart,
            bool osteochondrosis, bool obesity, bool asthma,
            bool myopia, bool glaucoma, bool retina, int goal)
        {
            // Критические — только ЛФК
            if (heart || retina || (age >= 60 && (hypertension || diabetes)))
                return "ЛФК";

            if (goal == 4) return "ЛФК";

            // Глаукома — никаких силовых и кардио
            if (glaucoma)
                return "Йога";

            // Остеохондроз
            if (osteochondrosis)
                return joints ? "ЛФК" : "Йога";

            // Суставы
            if (joints)
                return age >= 50 ? "ЛФК" : "Аквааэробика";

            // Ожирение
            if (obesity || weight >= 100)
                return "Аквааэробика";

            // Астма — без интенсивного кардио
            if (asthma)
                return goal == 1 ? "Пилатес" : "Йога";

            // Гипертония
            if (hypertension)
                return age >= 50 ? "ЛФК" : "Йога";

            // Диабет
            if (diabetes) return "Кардио";

            // Близорукость — избегаем силовых с весами
            if (myopia && goal == 1)
                return "Пилатес";

            // Пожилые
            if (age >= 60)
                return goal == 2 ? "Растяжка" : "Пилатес";

            if (age >= 50)
            {
                return goal switch
                {
                    0 => "Аэробика",
                    1 => "Пилатес",
                    2 => "Растяжка",
                    3 => "Йога",
                    _ => "Пилатес"
                };
            }

            if (age >= 40)
            {
                return goal switch
                {
                    0 => "Кардио",
                    1 => "Пилатес",
                    2 => "Растяжка",
                    3 => "Йога",
                    _ => "Йога"
                };
            }

            return goal switch
            {
                0 => weight > 80 ? "Аэробика" : "Кардио",
                1 => "Силовая тренировка",
                2 => "Растяжка",
                3 => "Йога",
                _ => "Йога"
            };
        }

        private bool IsInTimeSlot(int hour, int slot)
        {
            return slot switch
            {
                0 => hour >= 8 && hour < 12,
                1 => hour >= 12 && hour < 17,
                2 => hour >= 17 && hour < 21,
                _ => true
            };
        }

        private async void ConfirmBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing) return;
            _isProcessing = true;

            var confirmBtn = (Button)sender;
            confirmBtn.IsEnabled = false;
            confirmBtn.Content = "Записываем...";

            try
            {
                if (_recommendedClass == null || _recommendedSchedule == null) return;

                var existing = await SupabaseService.Client
                    .From<Booking>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                if (existing.Models.Count >= 3)
                { ErrorText.Text = "Максимум 3 активные записи!"; return; }

                if (existing.Models.Any(b => b.ScheduleId == _recommendedSchedule.Id))
                { ErrorText.Text = "Вы уже записаны на это занятие!"; return; }

                var subs = await SupabaseService.Client
                    .From<Subscription>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                bool hasSubscription = subs.Models.Any(s => s.ExpiresAt > DateTime.Now);
                double price = hasSubscription ? 0 : _recommendedClass.Price;

                var booking = new Booking
                {
                    UserId = _currentUser.Id,
                    ScheduleId = _recommendedSchedule.Id,
                    BookedAt = DateTime.Now,
                    Price = price
                };

                await SupabaseService.Client.From<Booking>().Insert(booking);

                await SupabaseService.Client
                    .From<Schedule>()
                    .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, _recommendedSchedule.Id)
                    .Set(s => s.CurrentCount, _recommendedSchedule.CurrentCount + 1)
                    .Update();

                string msg = hasSubscription
                    ? "Вы записаны! Занятие входит в абонемент 🎫"
                    : $"Вы записаны на «{_recommendedClass.Name}»! Стоимость: {price} ₽";

                MessageBox.Show(msg, "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                _isProcessing = false;
                confirmBtn.IsEnabled = true;
                confirmBtn.Content = "Записаться";
            }
        }
    }
}