using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TaskManager5.ViewModels;

namespace TaskManager5.Views
{
    /// <summary>
    /// Логіка взаємодії для WorkspaceView.xaml
    /// </summary>
    public partial class WorkspaceView : UserControl
    {
        private Point _lastRightClickPosition;

        public WorkspaceView()
        {
            InitializeComponent();

            // Підписуємось на зміну розміру Canvas
            WorkspaceCanvas.SizeChanged += WorkspaceCanvas_SizeChanged;
        }

        // При зміні розміру Canvas перевіряємо всі блоки
        private void WorkspaceCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DataContext is WorkspaceViewModel vm)
            {
                foreach (var blockVM in vm.TaskBlockViewModels)
                {
                    var block = blockVM.TaskBlock;

                    // Обмежуємо позицію блоку
                    double maxX = WorkspaceCanvas.ActualWidth - block.Width;
                    double maxY = WorkspaceCanvas.ActualHeight - block.Height;

                    if (block.X > maxX && maxX > 0)
                        block.X = maxX;

                    if (block.Y > maxY && maxY > 0)
                        block.Y = maxY;
                }
            }
        }

        private void Canvas_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Зберігаємо позицію кліка для створення блоку
            _lastRightClickPosition = e.GetPosition(WorkspaceCanvas);
        }

        private void CreateTask_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is WorkspaceViewModel vm)
            {
                // Передаємо координати кліка до команди
                vm.CreateTaskBlockCommand.Execute(_lastRightClickPosition);
            }
        }

        private void DeleteAllTasks_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is WorkspaceViewModel vm)
            {
                // Підтвердження видалення
                var result = MessageBox.Show(
                    "Ви впевнені, що хочете видалити всі завдання у цій вкладці?",
                    "Підтвердження видалення",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    vm.DeleteAllTaskBlocksCommand?.Execute(null);
                }
            }
        }
    }
}