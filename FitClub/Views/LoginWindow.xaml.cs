using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using FitClub.Services;
using User = FitClub.Models.User;

namespace FitClub.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            UpdateThemeIcon();
        }

        private void UpdateThemeIcon()
        {
            ThemeIcon.Text = ThemeService.IsDark ? "☀️" : "🌙";
            ThemeText.Text = ThemeService.IsDark ? " Светлая тема" : " Тёмная тема";
        }

        private void BtnTheme_Click_Act(object sender, RoutedEventArgs e)
        {
            ThemeService.Toggle();
            UpdateThemeIcon();
        }

        private void ThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            ThemeService.Toggle();
            UpdateThemeIcon();
        }

        private bool _passwordVisible = false;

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

        private async void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";
            string login = LoginBox.Text.Trim();
            string password = _passwordVisible ? PasswordVisible.Text : PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Заполните все поля!";
                return;
            }

            if (login.Length < 4)
            {
                ErrorText.Text = "Логин минимум 4 символа!";
                return;
            }

            try
            {
                LoginBtn.IsEnabled = false;
                LoginBtn.Content = "Входим...";

                var user = await AuthService.LoginAsync(login, password);

                if (user != null)
                {
                    if (user.GetIsAdmin())
                    {
                        var admin = new AdminWindow(user);
                        admin.Show();
                    }
                    else
                    {
                        var main = new MainWindow(user);
                        main.Show();
                    }
                    this.Close();
                }
                else
                {
                    ErrorText.Text = "Неверный логин или пароль!";
                }
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка подключения: " + ex.Message;
            }
            finally
            {
                LoginBtn.IsEnabled = true;
                LoginBtn.Content = "Войти";
            }
        }

        private void RegisterLink_Click(object sender, MouseButtonEventArgs e)
        {
            var reg = new RegisterWindow();
            reg.Show();
            this.Close();
        }

        private void ForgotPassword_Click(object sender, MouseButtonEventArgs e)
        {
            var forgot = new ForgotPasswordWindow();
            forgot.Show();
            this.Close();
        }
    }
}