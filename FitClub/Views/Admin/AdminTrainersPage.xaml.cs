using FitClub.Models;
using FitClub.Services;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FitClub.Views.Admin
{
    public partial class AdminTrainersPage : Page
    {
        public AdminTrainersPage()
        {
            InitializeComponent();
            _ = LoadData();
        }

        private void RussianOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁ\s]+$");
        }

        private void RussianText_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁ0-9\s.,!?;:()\-""']+$");
        }

        private async Task LoadData()
        {
            try
            {
                var result = await SupabaseService.Client.From<Trainer>().Get();
                TrainersList.ItemsSource = result.Models;
                await SupabaseService.PreloadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void AddTrainer_Click(object sender, RoutedEventArgs e)
        {
            AddForm.Visibility = AddForm.Visibility == Visibility.Collapsed
                ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void SaveTrainer_Click(object sender, RoutedEventArgs e)
        {
            FormError.Text = "";

            if (string.IsNullOrEmpty(TrainerName.Text))
            { FormError.Text = "Введите ФИО тренера!"; return; }

            if (SpecCombo.SelectedIndex < 0)
            { FormError.Text = "Выберите специализацию!"; return; }

            try
            {
                var spec = (SpecCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                var trainer = new Trainer
                {
                    FullName = TrainerName.Text.Trim(),
                    Specialization = spec,
                    Bio = TrainerBio.Text.Trim()
                };

                await SupabaseService.Client.From<Trainer>().Insert(trainer);
                TrainerName.Text = "";
                TrainerBio.Text = "";
                SpecCombo.SelectedIndex = -1;
                AddForm.Visibility = Visibility.Collapsed;
                await LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async void DeleteTrainer_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string id = btn.Tag?.ToString() ?? "";

            var result = MessageBox.Show("Удалить тренера?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await SupabaseService.Client
                    .From<Trainer>()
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