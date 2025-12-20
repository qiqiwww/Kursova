// Views/DeadlineDialog.xaml.cs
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

            // Заповнюємо хвилини (0, 15, 30, 45)
            for (int i = 0; i < 60; i += 15)
            {
                MinuteComboBox.Items.Add(i.ToString("D2"));
            }

            // Встановлюємо поточні або дефолтні значення
            if (currentDeadline.HasValue)
            {
                DeadlineDatePicker.SelectedDate = currentDeadline.Value.Date;
                HourComboBox.SelectedItem = currentDeadline.Value.Hour.ToString("D2");
                MinuteComboBox.SelectedItem = currentDeadline.Value.Minute.ToString("D2");
            }
            else
            {
                // Дефолт: сьогодні + 1 день, 12:00
                DeadlineDatePicker.SelectedDate = DateTime.Now.Date.AddDays(1);
                HourComboBox.SelectedIndex = 12; // 12:00
                MinuteComboBox.SelectedIndex = 0; // :00
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (DeadlineDatePicker.SelectedDate.HasValue &&
                HourComboBox.SelectedItem != null &&
                MinuteComboBox.SelectedItem != null)
            {
                var date = DeadlineDatePicker.SelectedDate.Value;
                int hour = int.Parse(HourComboBox.SelectedItem.ToString());
                int minute = int.Parse(MinuteComboBox.SelectedItem.ToString());

                SelectedDeadline = new DateTime(
                    date.Year, date.Month, date.Day,
                    hour, minute, 0
                );

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show(
                    "Будь ласка, оберіть дату та час",
                    "Помилка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
