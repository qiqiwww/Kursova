using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TaskManager5.Services;
using TaskManager5.ViewModels;

namespace TaskManager5
{
    /// <summary>
    /// Логіка взаємодії для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Клік по вкладці - перемикаємо
        private void Tab_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is WorkspaceViewModel workspace)
            {
                if (DataContext is MainViewModel mainVM)
                {
                    mainVM.SelectedWorkspace = workspace;
                }
            }
        }

        // Клік по хрестику - не перемикаємо вкладку
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true; // Зупиняємо поширення події
        }

        // Клік за назвою вкладки - перемикаємо (тільки одиночний клік)
        private void TabName_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1 && sender is TextBox textBox)
            {
                // Перемикаємо вкладку
                if (textBox.DataContext is WorkspaceViewModel workspace && DataContext is MainViewModel mainVM)
                {
                    mainVM.SelectedWorkspace = workspace;
                }
                e.Handled = true; // Зупиняємо поширення
            }
        }

        // Подвійний клік - включаємо режим редагування (БЕЗ перемикання вкладки)
        private void TabName_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.IsReadOnly = false;
                textBox.Focus();
                textBox.SelectAll();
                textBox.Cursor = Cursors.IBeam;
                e.Handled = true; // Зупиняємо подію, щоб не було перемикання
            }
        }

        // Втрата фокусу – вимикаємо режим редагування
        private void TabName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.IsReadOnly = true;
                // Курсор повернеться до Hand автоматично через Trigger у Style
            }
        }

        // Enter - завершуємо редагування
        private void TabName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && sender is TextBox textBox)
            {
                textBox.IsReadOnly = true;
                Keyboard.ClearFocus();
                // Курсор повернеться до Hand автоматично
            }
        }

        // Вихід з облікового запису 
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Ви впевнені, що хочете вийти з облікового запису?",
                "Підтвердження виходу",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Очищаємо сесію
                UserSession.CurrentUserId = 0;
                UserSession.CurrentUsername = null;

                // Очищаємо збережені облікові дані при виході
                CredentialsManager.ClearCredentials();

                // Відкриваємо вікно входу
                var loginWindow = new Views.LoginWindow();
                Application.Current.MainWindow = loginWindow;
                loginWindow.Show();
                this.Close();
            }
        }
    }
}