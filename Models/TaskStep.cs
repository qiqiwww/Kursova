// Models/TaskStep.cs (ИСПРАВЛЕННЫЙ)
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskManager5.Models
{
    /// <summary>
    /// Модель одного кроку задачі
    /// </summary>
    public class TaskStep : INotifyPropertyChanged
    {
        private string _description;
        private bool _isCompleted;
        private DateTime? _deadline;

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                _isCompleted = value;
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
