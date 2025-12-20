// ViewModels/MainViewModel.cs (ОНОВЛЕНИЙ)
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Microsoft.Win32;
using TaskManager5.Commands;
using TaskManager5.Models;
using TaskManager5.Services;

namespace TaskManager5.ViewModels
{
    /// <summary>
    /// ViewModel головного вікна, керує вкладками
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private WorkspaceViewModel _selectedWorkspace;
        private readonly DataManager _dataManager;

        public ObservableCollection<WorkspaceViewModel> Workspaces { get; set; }

        public WorkspaceViewModel SelectedWorkspace
        {
            get => _selectedWorkspace;
            set
            {
                // Знімаємо виділення з попередньої вкладки
                if (_selectedWorkspace != null)
                {
                    _selectedWorkspace.IsSelected = false;
                }

                SetProperty(ref _selectedWorkspace, value);

                // Виділяємо нову вкладку
                if (_selectedWorkspace != null)
                {
                    _selectedWorkspace.IsSelected = true;
                }
            }
        }

        // Команди
        public ICommand AddWorkspaceCommand { get; }
        public ICommand RemoveWorkspaceCommand { get; }
        public ICommand ChangeBackgroundCommand { get; }
        public ICommand RemoveBackgroundCommand { get; }

        public MainViewModel()
        {
            // ВАЖЛИВО: Передаємо UserId з поточної сесії
            _dataManager = new DataManager(UserSession.CurrentUserId);
            Workspaces = new ObservableCollection<WorkspaceViewModel>();

            // Ініціалізація команд
            AddWorkspaceCommand = new RelayCommand(AddWorkspace);
            RemoveWorkspaceCommand = new RelayCommand(RemoveWorkspace, CanRemoveWorkspace);
            ChangeBackgroundCommand = new RelayCommand(ChangeBackground);
            RemoveBackgroundCommand = new RelayCommand(RemoveBackground);

            // Завантажуємо дані з БД для поточного користувача
            LoadData();
        }

        private void LoadData()
        {
            var workspaces = _dataManager.LoadData();

            if (workspaces.Count == 0)
            {
                // Якщо БД порожня – створюємо першу вкладку
                var defaultWorkspace = new Workspace { Name = "Workspace 1" };
                _dataManager.AddWorkspace(defaultWorkspace);
                var defaultWorkspaceVM = new WorkspaceViewModel(defaultWorkspace, _dataManager);
                Workspaces.Add(defaultWorkspaceVM);
                SelectedWorkspace = defaultWorkspaceVM;
            }
            else
            {
                // Завантажуємо існуючі
                foreach (var workspace in workspaces)
                {
                    var workspaceVM = new WorkspaceViewModel(workspace, _dataManager);
                    Workspaces.Add(workspaceVM);
                }
                SelectedWorkspace = Workspaces.FirstOrDefault();
            }
        }

        private void AddWorkspace(object parameter)
        {
            var newWorkspace = new Workspace
            {
                Name = $"Workspace {Workspaces.Count + 1}"
            };

            _dataManager.AddWorkspace(newWorkspace);

            var newWorkspaceVM = new WorkspaceViewModel(newWorkspace, _dataManager);
            Workspaces.Add(newWorkspaceVM);
            SelectedWorkspace = newWorkspaceVM;
        }

        private void RemoveWorkspace(object parameter)
        {
            if (parameter is WorkspaceViewModel workspaceVM && Workspaces.Count > 1)
            {
                int index = Workspaces.IndexOf(workspaceVM);

                _dataManager.RemoveWorkspace(workspaceVM.Workspace);

                Workspaces.Remove(workspaceVM);

                // Вибираємо сусідню вкладку
                if (Workspaces.Count > 0)
                {
                    SelectedWorkspace = Workspaces[Math.Max(0, index - 1)];
                }
            }
        }

        private bool CanRemoveWorkspace(object parameter)
        {
            return Workspaces.Count > 1;
        }

        private void ChangeBackground(object parameter)
        {
            if (parameter is Workspace workspace)
            {
                // Відкриваємо діалог вибору файлу
                var openFileDialog = new OpenFileDialog
                {
                    Filter = "Зображення (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Всі файли (*.*)|*.*",
                    Title = "Виберіть фонове зображення"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    workspace.BackgroundImagePath = openFileDialog.FileName;
                    // DataManager автоматично збереже зміну через PropertyChanged
                }
            }
        }

        private void RemoveBackground(object parameter)
        {
            if (parameter is Workspace workspace)
            {
                workspace.BackgroundImagePath = null;
                // DataManager автоматично збереже зміну
            }
        }
    }
}