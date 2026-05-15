using FitClub.Models;
using FitClub.Services;
using System.Windows;
using System.Windows.Controls;

namespace FitClub.Views
{
    public partial class ClassesPage : Page
    {
        private User _currentUser;
        private List<Class> _classes = new();
        private List<Trainer> _trainers = new();

        public ClassesPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _classes = SupabaseService.Classes;
                _trainers = SupabaseService.Trainers;

                var displayList = _classes.Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    TrainerName = _trainers.FirstOrDefault(t => t.Id == c.TrainerId)?.FullName ?? "—",
                    Duration = $"{c.DurationMin} мин",
                    Price = $"{c.Price} ₽"
                }).ToList();

                ClassesList.ItemsSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void BookClass_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string classId = btn.Tag?.ToString() ?? "";

            var selectedClass = _classes.FirstOrDefault(c => c.Id == classId);
            if (selectedClass == null) return;

            var scheduleWindow = new BookingWindow(_currentUser, selectedClass, _trainers);
            scheduleWindow.ShowDialog();
        }
    }
}