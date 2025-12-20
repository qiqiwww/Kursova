// Views/TaskBlockControl.xaml.cs (ИСПРАВЛЕННЫЙ)
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using TaskManager5.Models;
using TaskManager5.ViewModels;
using TaskManager5.Views;

namespace TaskManager5.Views
{
    /// <summary>
    /// Логіка взаємодії для TaskBlockControl.xaml
    /// </summary>
    public partial class TaskBlockControl : UserControl
    {
        private bool _isDragging = false;
        private Point _dragStartPoint;
        private DispatcherTimer _deadlineTimer;

        public TaskBlockControl()
        {
            InitializeComponent();

            // Скидаємо перетягування якщо втратили фокус
            this.LostMouseCapture += (s, e) =>
            {
                _isDragging = false;
            };

            // Таймер для оновлення статусу дедлайнів кожну хвилину
            _deadlineTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(1)
            };
            _deadlineTimer.Tick += (s, e) => RefreshDeadlineStatus();
            _deadlineTimer.Start();

            this.Unloaded += (s, e) => _deadlineTimer?.Stop();
        }

        // Оновлення статусу дедлайнів (ИСПРАВЛЕНО)
        private void RefreshDeadlineStatus()
        {
            if (DataContext is TaskBlockViewModel vm)
            {
                // Викликаємо публічний метод для оновлення статусу блоку
                vm.TaskBlock.RefreshDeadlineStatus();

                // Викликаємо публічний метод для кожного кроку
                foreach (var step in vm.TaskBlock.Steps)
                {
                    step.RefreshDeadlineStatus();
                }
            }
        }

        // Знаходимо Canvas у візуальному дереві
        private Canvas FindCanvas()
        {
            DependencyObject parent = this;
            while (parent != null)
            {
                parent = VisualTreeHelper.GetParent(parent);
                if (parent is Canvas canvas)
                    return canvas;
            }
            return null;
        }

        // Початок перетягування
        private void HeaderBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Якщо клікнули на TextBox або Button – не перетягуємо
            if (e.OriginalSource is TextBox || e.OriginalSource is Button)
                return;

            Canvas canvas = FindCanvas();
            if (canvas != null)
            {
                _isDragging = true;
                _dragStartPoint = e.GetPosition(canvas);
                HeaderBorder.CaptureMouse();
                e.Handled = true;
            }
        }

        // Перетягування
        private void HeaderBorder_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && e.LeftButton == MouseButtonState.Pressed)
            {
                Canvas canvas = FindCanvas();
                if (canvas != null && DataContext is TaskBlockViewModel vm)
                {
                    Point currentPosition = e.GetPosition(canvas);

                    double offsetX = currentPosition.X - _dragStartPoint.X;
                    double offsetY = currentPosition.Y - _dragStartPoint.Y;

                    // Нова позиція блоку
                    double newX = vm.TaskBlock.X + offsetX;
                    double newY = vm.TaskBlock.Y + offsetY;

                    // Обмежуємо, щоб не виходив за кордон Canvas
                    if (newX < 0) newX = 0;
                    if (newY < 0) newY = 0;

                    double maxX = canvas.ActualWidth - vm.TaskBlock.Width;
                    double maxY = canvas.ActualHeight - vm.TaskBlock.Height;

                    if (newX > maxX && maxX > 0) newX = maxX;
                    if (newY > maxY && maxY > 0) newY = maxY;

                    // Оновлюємо позицію
                    vm.TaskBlock.X = newX;
                    vm.TaskBlock.Y = newY;

                    _dragStartPoint = currentPosition;
                }
            }
        }

        // Закінчення перетягування
        private void HeaderBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                HeaderBorder.ReleaseMouseCapture();
                e.Handled = true;
            }
        }

        // Якщо миша вийшла за межі вікна під час перетягування
        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (_isDragging && e.LeftButton != MouseButtonState.Pressed)
            {
                _isDragging = false;
                HeaderBorder.ReleaseMouseCapture();
            }
        }

        // Зміна розміру
        private void ResizeThumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            if (DataContext is TaskBlockViewModel vm)
            {
                double newWidth = vm.TaskBlock.Width + e.HorizontalChange;
                double newHeight = vm.TaskBlock.Height + e.VerticalChange;

                // Мінімальні розміри
                if (newWidth > 200)
                    vm.TaskBlock.Width = newWidth;

                if (newHeight > 150)
                    vm.TaskBlock.Height = newHeight;

                // Максимальні розміри (не більше від Canvas)
                Canvas canvas = FindCanvas();
                if (canvas != null)
                {
                    double maxWidth = canvas.ActualWidth - vm.TaskBlock.X;
                    double maxHeight = canvas.ActualHeight - vm.TaskBlock.Y;

                    if (vm.TaskBlock.Width > maxWidth && maxWidth > 200)
                        vm.TaskBlock.Width = maxWidth;

                    if (vm.TaskBlock.Height > maxHeight && maxHeight > 150)
                        vm.TaskBlock.Height = maxHeight;
                }
            }
        }

        // Встановлення дедлайну для блоку
        private void SetDeadline_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is TaskBlockViewModel vm)
            {
                var dialog = new DeadlineDialog(vm.TaskBlock.Deadline);
                dialog.Owner = Window.GetWindow(this);
                if (dialog.ShowDialog() == true)
                {
                    vm.TaskBlock.Deadline = dialog.SelectedDeadline;
                }
            }
        }

        // Видалення дедлайну блоку
        private void RemoveDeadline_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is TaskBlockViewModel vm)
            {
                vm.TaskBlock.Deadline = null;
            }
        }

        // Встановлення дедлайну для кроку
        private void SetStepDeadline_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && menuItem.Tag is TaskStep step)
            {
                var dialog = new DeadlineDialog(step.Deadline);
                dialog.Owner = Window.GetWindow(this);
                if (dialog.ShowDialog() == true)
                {
                    step.Deadline = dialog.SelectedDeadline;
                }
            }
        }

        // Видалення дедлайну кроку
        private void RemoveStepDeadline_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is TaskStep step)
            {
                step.Deadline = null;
            }
        }
    }
}