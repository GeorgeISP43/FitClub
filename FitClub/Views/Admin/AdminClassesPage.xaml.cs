using FitClub.Models;
using FitClub.Services;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FitClub.Views.Admin
{
    public partial class AdminClassesPage : Page
    {
        private List<Trainer> _trainers = new();

        private readonly Dictionary<string, double> _classPrices = new()
        {
            { "Йога", 800 },
            { "Пилатес", 900 },
            { "Силовая тренировка", 1200 },
            { "Кардио", 700 },
            { "Аэробика", 750 },
            { "Растяжка", 600 },
            { "ЛФК", 650 },
            { "Аквааэробика", 850 }
        };

        public AdminClassesPage()
        {
            InitializeComponent();
            _ = LoadData();
        }

        private void RussianText_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁ0-9\s.,!?;:()\-""']+$");
        }

        private void ClassNameCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClassNameCombo.SelectedItem is ComboBoxItem item)
            {
                string name = item.Content?.ToString() ?? "";
                if (_classPrices.TryGetValue(name, out double price))
                    ClassPrice.Text = price + " ₽";
            }
        }

        private async Task LoadData()
        {
            try
            {
                var trainersResult = await SupabaseService.Client.From<Trainer>().Get();
                _trainers = trainersResult.Models;
                TrainerCombo.ItemsSource = _trainers.Select(t => t.FullName).ToList();
                if (_trainers.Count > 0) TrainerCombo.SelectedIndex = 0;

                var classesResult = await SupabaseService.Client.From<Class>().Get();
                var displayList = classesResult.Models.Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    TrainerName = _trainers.FirstOrDefault(t => t.Id == c.TrainerId)?.FullName ?? "—",
                    Price = c.Price + " ₽",
                    Duration = c.DurationMin + " мин"
                }).ToList();

                ClassesList.ItemsSource = displayList;
                await SupabaseService.PreloadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void AddClass_Click(object sender, RoutedEventArgs e)
        {
            AddForm.Visibility = AddForm.Visibility == Visibility.Collapsed
                ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void SaveClass_Click(object sender, RoutedEventArgs e)
        {
            FormError.Text = "";

            if (ClassNameCombo.SelectedIndex < 0)
            { FormError.Text = "Выберите название занятия!"; return; }

            if (DurationCombo.SelectedIndex < 0)
            { FormError.Text = "Выберите длительность!"; return; }

            try
            {
                string name = (ClassNameCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                int duration = DurationCombo.SelectedIndex switch
                {
                    0 => 30,
                    1 => 45,
                    2 => 60,
                    3 => 90,
                    4 => 120,
                    _ => 60
                };
                double price = _classPrices.TryGetValue(name, out double p) ? p : 0;
                var trainer = TrainerCombo.SelectedIndex >= 0 ? _trainers[TrainerCombo.SelectedIndex] : null;

                var cls = new Class
                {
                    Name = name,
                    Description = ClassDesc.Text.Trim(),
                    TrainerId = trainer?.Id ?? "",
                    Price = price,
                    DurationMin = duration
                };

                await SupabaseService.Client.From<Class>().Insert(cls);
                ClassDesc.Text = "";
                ClassNameCombo.SelectedIndex = -1;
                DurationCombo.SelectedIndex = -1;
                ClassPrice.Text = "";
                AddForm.Visibility = Visibility.Collapsed;
                await LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async void DeleteClass_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string id = btn.Tag?.ToString() ?? "";

            var result = MessageBox.Show("Удалить занятие?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await SupabaseService.Client
                    .From<Class>()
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