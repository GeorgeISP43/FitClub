using FitClub.Models;
using FitClub.Services;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace FitClub.Views
{
    public partial class AddBodyMetricWindow : Window
    {
        private User _currentUser;

        public AddBodyMetricWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void Number_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9.,]+$");
        }

        private async void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            string heightStr = HeightBox.Text.Trim().Replace(",", ".");
            string weightStr = WeightBox.Text.Trim().Replace(",", ".");
            string waistStr = WaistBox.Text.Trim().Replace(",", ".");
            string chestStr = ChestBox.Text.Trim().Replace(",", ".");
            string hipsStr = HipsBox.Text.Trim().Replace(",", ".");

            if (string.IsNullOrEmpty(heightStr) || string.IsNullOrEmpty(weightStr) ||
                string.IsNullOrEmpty(waistStr) || string.IsNullOrEmpty(chestStr) ||
                string.IsNullOrEmpty(hipsStr))
            {
                ErrorText.Text = "Заполните все поля!";
                return;
            }

            if (!double.TryParse(heightStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double height))
            { ErrorText.Text = "Введите корректный рост!"; return; }

            if (!double.TryParse(weightStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double weight))
            { ErrorText.Text = "Введите корректный вес!"; return; }

            if (!double.TryParse(waistStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double waist))
            { ErrorText.Text = "Введите корректный обхват талии!"; return; }

            if (!double.TryParse(chestStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double chest))
            { ErrorText.Text = "Введите корректный обхват груди!"; return; }

            if (!double.TryParse(hipsStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double hips))
            { ErrorText.Text = "Введите корректный обхват бёдер!"; return; }

            if (height < 50 || height > 250)
            {
                ErrorText.Text = "Введите корректный рост (50-250 см)!";
                return;
            }

            try
            {
                var metric = new BodyMetric
                {
                    UserId = _currentUser.Id,
                    RecordedAt = DateTime.Now,
                    HeightCm = height,
                    WeightKg = weight,
                    WaistCm = waist,
                    ChestCm = chest,
                    HipsCm = hips,
                    Notes = NotesBox.Text.Trim()
                };

                await SupabaseService.Client.From<BodyMetric>().Insert(metric);

                double bmi = metric.GetBmi();
                string category = metric.GetBmiCategory();
                string advice = metric.GetBmiAdvice();

                MessageBox.Show(
                    "Замер сохранён!\nВаш ИМТ: " + bmi + " — " + category + "\n\n💡 " + advice,
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка: " + ex.Message;
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}