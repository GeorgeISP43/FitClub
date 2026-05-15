using FitClub.Services;
using MimeKit;
using MailKit.Net.Smtp;
using System.Windows;
using System.Windows.Input;
using System.Text.RegularExpressions;

namespace FitClub.Views
{
    public partial class ForgotPasswordWindow : Window
    {
        private string _resetCode = "";
        private string _userId = "";

        public ForgotPasswordWindow()
        {
            InitializeComponent();
        }

        private async void SendCode_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";
            SuccessText.Text = "";

            string email = EmailBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(email))
            { ErrorText.Text = "Введите email!"; return; }

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            { ErrorText.Text = "Введите корректный email!"; return; }

            try
            {
                var user = await AuthService.FindByEmailAsync(email);

                if (user == null)
                { ErrorText.Text = "Пользователь с таким email не найден!"; return; }

                _userId = user.Id;

                // Генерируем 6-значный код
                _resetCode = new Random().Next(100000, 999999).ToString();

                // Отправляем email
                await SendEmailAsync(email, user.FullName, _resetCode);

                Step1.Visibility = Visibility.Collapsed;
                Step2.Visibility = Visibility.Visible;
                UserLoginText.Text = user.Login;
                SuccessText.Text = $"Код отправлен на {email}";
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка отправки: " + ex.Message;
            }
        }

        private async Task SendEmailAsync(string toEmail, string name, string code)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("FitClub", "forupandpp@gmail.com"));
            message.To.Add(new MailboxAddress(name, toEmail));
            message.Subject = "Восстановление пароля FitClub";

            message.Body = new TextPart("html")
            {
                Text = $@"
                <div style='font-family: Arial, sans-serif; max-width: 500px; margin: 0 auto;'>
                    <div style='background: #1D9E75; padding: 24px; border-radius: 12px 12px 0 0;'>
                        <h1 style='color: white; margin: 0;'>💪 FitClub</h1>
                    </div>
                    <div style='background: #f9f9f9; padding: 24px; border-radius: 0 0 12px 12px;'>
                        <h2>Восстановление пароля</h2>
                        <p>Здравствуйте, <b>{name}</b>!</p>
                        <p>Ваш код для сброса пароля:</p>
                        <div style='background: #1D9E75; color: white; font-size: 32px; 
                                    font-weight: bold; text-align: center; padding: 16px; 
                                    border-radius: 8px; letter-spacing: 8px;'>
                            {code}
                        </div>
                        <p style='color: #666; font-size: 13px; margin-top: 16px;'>
                            Код действителен 15 минут. Если вы не запрашивали сброс пароля — 
                            проигнорируйте это письмо.
                        </p>
                    </div>
                </div>"
            };

            using var client = new SmtpClient();
            await client.ConnectAsync("smtp.gmail.com", 587, false);
            await client.AuthenticateAsync("forupandpp@gmail.com", "lrgtgunjmduqoxtb");
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        private async void ResetPassword_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            string code = CodeBox.Text.Trim();
            string newPassword = NewPasswordBox.Text.Trim();

            if (string.IsNullOrEmpty(code))
            { ErrorText.Text = "Введите код!"; return; }

            if (code != _resetCode)
            { ErrorText.Text = "Неверный код!"; return; }

            if (newPassword.Length < 6)
            { ErrorText.Text = "Пароль минимум 6 символов!"; return; }

            if (newPassword.Length > 12)
            { ErrorText.Text = "Пароль максимум 12 символов!"; return; }

            try
            {
                bool success = await AuthService.UpdatePasswordAsync(_userId, newPassword);

                if (success)
                {
                    MessageBox.Show("Пароль успешно изменён!", "Готово",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    var login = new LoginWindow();
                    login.Show();
                    this.Close();
                }
                else
                {
                    ErrorText.Text = "Ошибка смены пароля!";
                }
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка: " + ex.Message;
            }
        }

        private void BackToLogin_Click(object sender, MouseButtonEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}