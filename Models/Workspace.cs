using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskManager5.Models
{
    /// <summary>
    /// Модель вкладки (workspace) з задачами
    /// </summary>
    public class Workspace : INotifyPropertyChanged
    {
        private string _name;
        private string _backgroundImagePath;

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public string BackgroundImagePath
        {
            get => _backgroundImagePath;
            set
            {
                _backgroundImagePath = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<TaskBlock> TaskBlocks { get; set; }

        public Workspace()
        {
            TaskBlocks = new ObservableCollection<TaskBlock>();
            Name = "Новая вкладка";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
