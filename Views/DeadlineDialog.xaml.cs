using System;
using System.Windows;

namespace TaskManager5.Views
{
    public partial class DeadlineDialog : Window
    {
        public DateTime? SelectedDeadline { get; private set; }

        public DeadlineDialog(DateTime? currentDeadline = null)
        {
            InitializeComponent();

            // Заповнюємо години (0-23)
            for (int i = 0; i < 24; i++)
            {
                HourComboBox.Items.Add(i.ToString("D2"));
            }

            // Заповнюємо хвилини (0, 15, 30, 45) - але можна вписати будь-які
            for (int i = 0; i < 60; i += 15)
            {
                MinuteComboBox.Items.Add(i.ToString("D2"));
            }

            // Встановлюємо поточні або дефолтні значення
            if (currentDeadline.HasValue)
            {
                DeadlineDatePicker.SelectedDate = currentDeadline.Value.Date;
                HourComboBox.Text = currentDeadline.Value.Hour.ToString("D2");
                MinuteComboBox.Text = currentDeadline.Value.Minute.ToString("D2");
            }
            else
            {
                // Дефолт: сьогодні + 1 день, 12:00
                DeadlineDatePicker.SelectedDate = DateTime.Now.Date.AddDays(1);
                HourComboBox.Text = "12";
                MinuteComboBox.Text = "00";
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (!DeadlineDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Будь ласка, оберіть дату",
                    "Помилка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            // Валідація години
            if (!int.TryParse(HourComboBox.Text, out int hour) || hour < 0 || hour > 23)
            {
                MessageBox.Show(
                    "Години повинні бути від 0 до 23",
                    "Помилка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            // Валідація хвилин
            if (!int.TryParse(MinuteComboBox.Text, out int minute) || minute < 0 || minute > 59)
            {
                MessageBox.Show(
                    "Хвилини повинні бути від 0 до 59",
                    "Помилка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            var date = DeadlineDatePicker.SelectedDate.Value;
            SelectedDeadline = new DateTime(
                date.Year, date.Month, date.Day,
                hour, minute, 0
            );

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}