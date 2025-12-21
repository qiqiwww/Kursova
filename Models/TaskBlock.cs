using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using TaskManager5.Models;

namespace TaskManager5.Models
{
    /// <summary>
    /// Модель блоку задачі з позицією та розміром
    /// </summary>
    public class TaskBlock : INotifyPropertyChanged
    {
        private string _title;
        private double _x;
        private double _y;
        private double _width;
        private double _height;
        private DateTime? _deadline;

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        public DateTime? Deadline
        {
            get => _deadline;
            set
            {
                _deadline = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsDeadlineClose));
                OnPropertyChanged(nameof(IsDeadlineOverdue));
            }
        }

        // Дедлайн близько (менше 24 годин)
        public bool IsDeadlineClose
        {
            get
            {
                if (!Deadline.HasValue) return false;
                var timeRemaining = Deadline.Value - DateTime.Now;
                return timeRemaining.TotalHours > 0 && timeRemaining.TotalHours <= 24;
            }
        }

        // Дедлайн прострочений
        public bool IsDeadlineOverdue
        {
            get
            {
                if (!Deadline.HasValue) return false;
                return Deadline.Value < DateTime.Now;
            }
        }

        // Всі кроки виконані
        public bool AreAllStepsCompleted
        {
            get
            {
                if (Steps == null || Steps.Count == 0)
                    return false;

                return Steps.All(step => step.IsCompleted);
            }
        }

        public ObservableCollection<TaskStep> Steps { get; set; }

        // Позиція на Canvas
        public double X
        {
            get => _x;
            set
            {
                _x = value;
                OnPropertyChanged();
            }
        }

        public double Y
        {
            get => _y;
            set
            {
                _y = value;
                OnPropertyChanged();
            }
        }

        // Розмір блоку
        public double Width
        {
            get => _width;
            set
            {
                _width = value;
                OnPropertyChanged();
            }
        }

        public double Height
        {
            get => _height;
            set
            {
                _height = value;
                OnPropertyChanged();
            }
        }

        public TaskBlock()
        {
            Steps = new ObservableCollection<TaskStep>();
            // Дефолтні значення
            Width = 250;
            Height = 200;

            // Підписуємося на зміни в колекції кроків
            Steps.CollectionChanged += Steps_CollectionChanged;
        }

        // Метод для ініціалізації підписок після завантаження з БД
        public void InitializeStepSubscriptions()
        {
            foreach (var step in Steps)
            {
                step.PropertyChanged += Step_PropertyChanged;
            }
        }

        private void Steps_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Відписуємося від старих кроків
            if (e.OldItems != null)
            {
                foreach (TaskStep step in e.OldItems)
                {
                    step.PropertyChanged -= Step_PropertyChanged;
                }
            }

            // Підписуємося на нові кроки
            if (e.NewItems != null)
            {
                foreach (TaskStep step in e.NewItems)
                {
                    step.PropertyChanged += Step_PropertyChanged;
                }
            }

            // Оновлюємо статус виконання
            OnPropertyChanged(nameof(AreAllStepsCompleted));
        }

        private void Step_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // Якщо змінився статус виконання кроку - оновлюємо загальний статус
            if (e.PropertyName == nameof(TaskStep.IsCompleted))
            {
                OnPropertyChanged(nameof(AreAllStepsCompleted));
            }
        }

        // Публічний метод для оновлення статусу дедлайну
        public void RefreshDeadlineStatus()
        {
            OnPropertyChanged(nameof(IsDeadlineClose));
            OnPropertyChanged(nameof(IsDeadlineOverdue));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}