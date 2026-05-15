using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using FitClub.Services;

namespace FitClub.Views
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            UpdateThemeIcon();
        }

        private void UpdateThemeIcon()
        {
            ThemeIcon.Text = ThemeService.IsDark ? "☀️" : "🌙";
            ThemeText.Text = ThemeService.IsDark ? " Светлая тема" : " Тёмная тема";
        }

        private void ThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            ThemeService.Toggle();
            UpdateThemeIcon();
        }

        private bool _passwordVisible = false;

        private void FullName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[а-яА-ЯёЁ\s]+$");
        }

        private void Login_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[a-zA-Z0-9_]+$");
        }

        private void Password_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[a-zA-Z0-9!@#$%^&*]+$");
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            var pb = (System.Windows.Controls.PasswordBox)sender;
            string filtered = Regex.Replace(pb.Password, @"[^a-zA-Z0-9!@#$%^&*]", "");
            if (pb.Password != filtered)
                pb.Password = filtered;
        }

        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            _passwordVisible = !_passwordVisible;
            if (_passwordVisible)
            {
                PasswordVisible.Text = PasswordBox.Password;
                PasswordVisible.Visibility = Visibility.Visible;
                PasswordBox.Visibility = Visibility.Collapsed;
                EyeIcon.Text = "🙈";
            }
            else
            {
                PasswordBox.Password = PasswordVisible.Text;
                PasswordBox.Visibility = Visibility.Visible;
                PasswordVisible.Visibility = Visibility.Collapsed;
                EyeIcon.Text = "👁";
            }
        }

        private async void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            string login = LoginBox.Text.Trim();
            string fullName = FullNameBox.Text.Trim();
            string email = EmailBox.Text.Trim().ToLower();
            string password = _passwordVisible ? PasswordVisible.Text : PasswordBox.Password;

            if (string.IsNullOrEmpty(fullName))
            { ErrorText.Text = "Введите ФИО!"; return; }

            if (string.IsNullOrEmpty(login))
            { ErrorText.Text = "Введите логин!"; return; }

            if (login.Length < 4)
            { ErrorText.Text = "Логин минимум 4 символа!"; return; }

            if (string.IsNullOrEmpty(email))
            { ErrorText.Text = "Введите email!"; return; }

            // Проверка формата email
            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            { ErrorText.Text = "Введите корректный email!"; return; }

            if (string.IsNullOrEmpty(password))
            { ErrorText.Text = "Введите пароль!"; return; }

            if (password.Length < 6)
            { ErrorText.Text = "Пароль минимум 6 символов!"; return; }

            try
            {
                RegisterBtn.IsEnabled = false;
                RegisterBtn.Content = "Регистрируем...";

                var (success, error) = await AuthService.RegisterAsync(
                    login, password, fullName, email);

                if (success)
                {
                    MessageBox.Show("Аккаунт создан! Теперь войдите.", "Успешно",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    var loginWindow = new LoginWindow();
                    loginWindow.Show();
                    this.Close();
                }
                else
                {
                    ErrorText.Text = error;
                }
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                RegisterBtn.IsEnabled = true;
                RegisterBtn.Content = "Зарегистрироваться";
            }
        }

        private void LoginLink_Click(object sender, MouseButtonEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }

    }
}