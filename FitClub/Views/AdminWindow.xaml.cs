using FitClub.Models;
using FitClub.Services;
using FitClub.Views.Admin;
using System.Windows;
using System.Windows.Controls;

namespace FitClub.Views
{
    public partial class AdminWindow : Window
    {
        private User _currentUser;
        private Button? _activeNavButton;

        public AdminWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            NavigateTo(BtnUsers, new AdminUsersPage());
        }

        private void NavigateTo(Button btn, Page page)
        {
            if (_activeNavButton != null)
                _activeNavButton.Style = (Style)FindResource("NavButtonStyle");

            btn.Style = (Style)FindResource("NavButtonActiveStyle");
            _activeNavButton = btn;

            AdminFrame.Navigate(page);
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string tag = btn.Tag?.ToString() ?? "";

            Page page = tag switch
            {
                "users" => new AdminUsersPage(),
                "trainers" => new AdminTrainersPage(),
                "classes" => new AdminClassesPage(),
                "schedules" => new AdminSchedulesPage(),
                "bookings" => new AdminBookingsPage(),
                "subscriptions" => new AdminSubscriptionsPage(),
                _ => new AdminUsersPage()
            };

            NavigateTo(btn, page);
        }

        private void UpdateThemeIcon()
        {
            ThemeIcon.Text = ThemeService.IsDark ? "☀️" : "🌙";
            ThemeText.Text = ThemeService.IsDark ? "Светлая тема" : "Тёмная тема";
        }

        private void BtnTheme_Click(object sender, RoutedEventArgs e)
        {
            ThemeService.Toggle();
            UpdateThemeIcon();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Выйти из аккаунта?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var reg = new RegisterWindow();
                reg.Show();
                this.Close();
            }
        }
    }
}
