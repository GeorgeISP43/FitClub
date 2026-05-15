using FitClub.Models;
using FitClub.Services;
using System.Windows;
using System.Windows.Controls;

namespace FitClub.Views
{
    public partial class SubscriptionsPage : Page
    {
        private User _currentUser;
        private bool _isAdding = false;

        public SubscriptionsPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadDataAsync();
        }

        private async void LoadDataAsync()
        {
            try
            {
                var subs = await SupabaseService.Client
                    .From<Subscription>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                var activeSubs = subs.Models
                    .Where(s => s.ExpiresAt > DateTime.Now)
                    .Select(s => new
                    {
                        s.Id,
                        TypeName = s.Type,
                        FullName = _currentUser.FullName,
                        Phone = _currentUser.Email,
                        Period = $"{s.BookedAt:d MMMM yyyy} — {s.ExpiresAt:d MMMM yyyy}",
                        Price = $"{s.Price:N0} ₽",
                        DaysLeft = (s.ExpiresAt - DateTime.Now).Days
                    }).ToList();

                EmptyText.Visibility = activeSubs.Count == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;

                SubsList.ItemsSource = activeSubs;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void AddSubscription_Click(object sender, RoutedEventArgs e)
        {
            if (_isAdding) return;
            _isAdding = true;

            var window = new AddSubscriptionWindow(_currentUser);
            window.ShowDialog();
            LoadDataAsync();

            _isAdding = false;
        }

        private async void CancelSub_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            string subId = btn.Tag?.ToString() ?? "";

            var result = MessageBox.Show("Отменить абонемент?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await SupabaseService.Client
                    .From<Subscription>()
                    .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, subId)
                    .Delete();

                MessageBox.Show("Абонемент отменён!", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}