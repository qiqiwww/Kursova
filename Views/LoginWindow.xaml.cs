using System.Windows;
using System.Windows.Input;
using TaskManager5.Services;

namespace TaskManager5.Views
{
    public partial class LoginWindow : Window
    {
        private readonly UserService _userService;

        public LoginWindow()
        {
            InitializeComponent();
            _userService = new UserService();

            // Enter для входу
            UsernameTextBox.KeyDown += OnKeyDown;
            PasswordBox.KeyDown += OnKeyDown;

            // Завантажуємо збережені облікові дані, якщо вони є
            LoadSavedCredentials();
        }

        /// <summary>
        /// Завантаження збережених облікових даних
        /// </summary>
        private void LoadSavedCredentials()
        {
            var credentials = CredentialsManager.LoadCredentials();
            if (credentials.HasValue)
            {
                UsernameTextBox.Text = credentials.Value.username;
                PasswordBox.Password = credentials.Value.password;
                RememberMeCheckBox.IsChecked = true;

                // Автоматичний вхід, якщо є збережені дані
                TryAutoLogin();
            }
        }

        /// <summary>
        /// Спроба автоматичного входу
        /// </summary>
        private void TryAutoLogin()
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return;

            // Намагаємось увійти
            long? userId = _userService.AuthenticateUser(username, password);

            if (userId.HasValue)
            {
                // Успішний вхід
                UserSession.CurrentUserId = userId.Value;
                UserSession.CurrentUsername = username;

                // Відкриваємо головне вікно
                var mainWindow = new MainWindow();
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                this.Close();
            }
            else
            {
                // Якщо дані неправильні, очищаємо збережені облікові дані
                CredentialsManager.ClearCredentials();
                RememberMeCheckBox.IsChecked = false;
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LoginButton_Click(null, null);
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Валідація
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Введіть логін та пароль");
                return;
            }

            // Спроба входу
            long? userId = _userService.AuthenticateUser(username, password);

            if (userId.HasValue)
            {
                // Успішний вхід

                // Зберігаємо облікові дані, якщо встановлено прапорець
                if (RememberMeCheckBox.IsChecked == true)
                {
                    CredentialsManager.SaveCredentials(username, password);
                }
                else
                {
                    // Видаляємо збережені дані, якщо прапорець знято
                    CredentialsManager.ClearCredentials();
                }

                UserSession.CurrentUserId = userId.Value;
                UserSession.CurrentUsername = username;

                // Відкриваємо головне вікно
                var mainWindow = new MainWindow();
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                this.Close();
            }
            else
            {
                ShowError("Невірний логін або пароль");

                // Очищаємо збережені дані при невдалому вході
                CredentialsManager.ClearCredentials();
            }
        }

        private void RegisterLink_Click(object sender, MouseButtonEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }
    }
}