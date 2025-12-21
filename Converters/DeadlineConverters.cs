using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace TaskManager5.Converters
{
    /// <summary>
    /// Конвертер для кольору обводки залежно від дедлайну та статусу виконання
    /// </summary>
    public class DeadlineToBorderBrushConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // Перевіряємо чи є третій параметр (статус виконання)
            bool areAllStepsCompleted = values.Length >= 3 && values[2] is bool completed && completed;
            bool isDeadlineClose = values.Length >= 1 && values[0] is bool close && close;
            bool isDeadlineOverdue = values.Length >= 2 && values[1] is bool overdue && overdue;

            // Пріоритет: спочатку перевіряємо чи все виконано
            if (areAllStepsCompleted)
            {
                // Зелений для виконаних завдань (яскравий і помітний)
                return new LinearGradientBrush(
                    Color.FromRgb(76, 175, 80),   // #4CAF50
                    Color.FromRgb(56, 142, 60),   // #388E3C
                    new Point(0, 0),
                    new Point(1, 1)
                );
            }
            else if (isDeadlineOverdue)
            {
                // Червоний для прострочених
                return new LinearGradientBrush(
                    Color.FromRgb(255, 50, 50),
                    Color.FromRgb(200, 30, 30),
                    new Point(0, 0),
                    new Point(1, 1)
                );
            }
            else if (isDeadlineClose)
            {
                // Помаранчевий для близьких
                return new LinearGradientBrush(
                    Color.FromRgb(255, 165, 0),
                    Color.FromRgb(255, 140, 0),
                    new Point(0, 0),
                    new Point(1, 1)
                );
            }

            // Стандартний сірий
            return new LinearGradientBrush(
                Color.FromRgb(85, 85, 85),
                Color.FromRgb(119, 119, 119),
                new Point(0, 0),
                new Point(1, 1)
            );
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Конвертер для кольору обводки кроку
    /// </summary>
    public class StepDeadlineToBorderBrushConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return new SolidColorBrush(Color.FromArgb(32, 255, 255, 255));

            bool isDeadlineClose = values[0] is bool close && close;
            bool isDeadlineOverdue = values[1] is bool overdue && overdue;

            if (isDeadlineOverdue)
            {
                // Червона обводка для прострочених
                return new SolidColorBrush(Color.FromArgb(180, 255, 80, 80));
            }
            else if (isDeadlineClose)
            {
                // Помаранчева обводка для близьких
                return new SolidColorBrush(Color.FromArgb(180, 255, 165, 0));
            }

            // Стандартна біла
            return new SolidColorBrush(Color.FromArgb(32, 255, 255, 255));
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Конвертер DateTime? до рядка для відображення
    /// </summary>
    public class DeadlineToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime deadline)
            {
                return deadline.ToString("dd.MM.yyyy HH:mm");
            }
            return "Не встановлено";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Конвертер для видимості іконки дедлайну
    /// </summary>
    public class DeadlineToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}