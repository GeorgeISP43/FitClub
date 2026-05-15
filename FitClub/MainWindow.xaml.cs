using FitClub.Models;
using FitClub.Services;
using FitClub.Views;
using System.Windows;
using System.Windows.Controls;

namespace FitClub
{
    public partial class MainWindow : Window
    {
        private User _currentUser;
        private Button? _activeNavButton;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            UserNameText.Text = user.FullName;
            NavigateTo(BtnDashboard, new DashboardPage(_currentUser));
        }

        private void NavigateTo(Button btn, Page page)
        {
            if (_activeNavButton != null)
                _activeNavButton.Style = (Style)FindResource("NavButtonStyle");

            btn.Style = (Style)FindResource("NavButtonActiveStyle");
            _activeNavButton = btn;

            MainFrame.Navigate(page);
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string tag = btn.Tag?.ToString() ?? "";

            if (tag == "autobooking")
            {
                var window = new AutoBookingWindow(_currentUser);
                window.ShowDialog();
                return;
            }

            Page page = tag switch
            {
                "clubinfo" => new ClubInfoPage(),
                "dashboard" => new DashboardPage(_currentUser),
                "classes" => new ClassesPage(_currentUser),
                "bookings" => new BookingsPage(_currentUser),
                "subscriptions" => new SubscriptionsPage(_currentUser),
                "body" => new BodyMetricsPage(_currentUser),
                _ => new DashboardPage(_currentUser)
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