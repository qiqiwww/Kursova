using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TaskManager5.Services;

namespace TaskManager5.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly UserService _userService;

        public RegisterWindow()
        {
            InitializeComponent();
            _userService = new UserService();

            // Enter для реєстрації
            UsernameTextBox.KeyDown += OnKeyDown;
            PasswordBox.KeyDown += OnKeyDown;
            ConfirmPasswordBox.KeyDown += OnKeyDown;
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                RegisterButton_Click(null, null);
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            // Валідація
            if (string.IsNullOrEmpty(username))
            {
                ShowError("Введіть логін");
                return;
            }

            if (username.Length < 3)
            {
                ShowError("Логін має містити мінімум 3 символи");
                return;
            }

            if (username.Length > 16)
            {
                ShowError("Логін має містити не більше 16 символів");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowError("Введіть пароль");
                return;
            }

            if (password.Length < 6)
            {
                ShowError("Пароль має містити мінімум 6 символів");
                return;
            }

            if (password.Length > 24)
            {
                ShowError("Пароль має містити не більше 24 символів");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Паролі не співпадають");
                return;
            }

            // Спроба реєстрації
            var result = _userService.RegisterUser(username, password);

            if (result.Success)
            {
                MessageBox.Show(
                    "Реєстрація успішна! Тепер ви можете увійти.",
                    "Успіх",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Переходимо до вікна входу
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
            else
            {
                ShowError(result.ErrorMessage);
            }
        }

        private void LoginLink_Click(object sender, MouseButtonEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }
    }
}
