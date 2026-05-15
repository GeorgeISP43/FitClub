using FitClub.Models;
using FitClub.Services;
using System.Windows;

namespace FitClub.Views
{
    public partial class AddSubscriptionWindow : Window
    {
        private User _currentUser;

        private readonly (string Type, double Price, int Days)[] _plans =
        {
            ("Базовый", 2500, 30),
            ("Стандарт", 4500, 60),
            ("Премиум", 7000, 90)
        };

        public AddSubscriptionWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            TypeCombo.SelectedIndex = 0;
        }

        private void TypeCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (TypeCombo.SelectedIndex < 0) return;
            var plan = _plans[TypeCombo.SelectedIndex];
            PriceText.Text = $"{plan.Price:N0} ₽";
            PayAmountText.Text = $"{plan.Price:N0} ₽";
            var from = DateTime.Now;
            var to = from.AddDays(plan.Days);
            PeriodText.Text = $"{from:d MMMM} — {to:d MMMM yyyy}";
        }

        private async void ConfirmBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            try
            {
                var existing = await SupabaseService.Client
                    .From<Subscription>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                var active = existing.Models.Where(s => s.ExpiresAt > DateTime.Now).ToList();
                if (active.Count >= 1)
                {
                    ErrorText.Text = "У вас уже есть активный абонемент!";
                    return;
                }

                var plan = _plans[TypeCombo.SelectedIndex];

                var result = MessageBox.Show(
                    $"Подтверждаете оформление абонемента «{plan.Type}»?\n\n" +
                    $"Сумма: {plan.Price:N0} ₽\n" +
                    $"Убедитесь что перевели оплату на карту 4276 1234 5678 9012",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes) return;

                var sub = new Subscription
                {
                    UserId = _currentUser.Id,
                    Type = plan.Type,
                    Price = plan.Price,
                    BookedAt = DateTime.Now,
                    ExpiresAt = DateTime.Now.AddDays(plan.Days)
                };

                await SupabaseService.Client.From<Subscription>().Insert(sub);

                MessageBox.Show(
                    $"Абонемент «{plan.Type}» оформлен! ✅\n\n" +
                    $"Действует до: {sub.ExpiresAt:d MMMM yyyy}\n\n" +
                    $"Приходите в клуб с чеком об оплате!",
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