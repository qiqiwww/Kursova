using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TaskManager5.Commands;
using TaskManager5.Models;
using TaskManager5.Services;
using TaskManager5.ViewModels;

namespace TaskManager5.ViewModels
{
    /// <summary>
    /// ViewModel для workspace (вкладки)
    /// </summary>
    public class WorkspaceViewModel : BaseViewModel
    {
        private Workspace _workspace;
        private bool _isSelected;
        private readonly DataManager _dataManager;

        public Workspace Workspace
        {
            get => _workspace;
            set => SetProperty(ref _workspace, value);
        }

        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public ObservableCollection<TaskBlockViewModel> TaskBlockViewModels { get; set; }

        public ICommand CreateTaskBlockCommand { get; }
        public ICommand DeleteAllTaskBlocksCommand { get; }

        public WorkspaceViewModel(Workspace workspace, DataManager dataManager)
        {
            Workspace = workspace;
            _dataManager = dataManager;
            TaskBlockViewModels = new ObservableCollection<TaskBlockViewModel>();

            CreateTaskBlockCommand = new RelayCommand(CreateTaskBlock);
            DeleteAllTaskBlocksCommand = new RelayCommand(DeleteAllTaskBlocks);

            // Завантажуємо існуючі блоки
            foreach (var block in workspace.TaskBlocks)
            {
                var vm = new TaskBlockViewModel(block);
                vm.BlockDeleted += OnBlockDeleted;
                TaskBlockViewModels.Add(vm);
            }
        }

        private void CreateTaskBlock(object parameter)
        {
            // parameter - це Point з координатами кліку миші
            Point position = parameter is Point p ? p : new Point(50, 50);

            var newBlock = new TaskBlock
            {
                Title = "Нове завдання",
                X = position.X,
                Y = position.Y,
                Width = 280,
                Height = 250
            };

            // Додаємо перший крок за умовчанням
            newBlock.Steps.Add(new TaskStep { Description = "Крок 1" });

            // Зберігаємо у БД
            _dataManager.AddTaskBlock(Workspace, newBlock);

            // Додаємо до колекції
            Workspace.TaskBlocks.Add(newBlock);

            var vm = new TaskBlockViewModel(newBlock);
            vm.BlockDeleted += OnBlockDeleted;
            TaskBlockViewModels.Add(vm);
        }

        private void OnBlockDeleted(object sender, TaskBlock block)
        {
            if (sender is TaskBlockViewModel vm)
            {
                vm.BlockDeleted -= OnBlockDeleted;
                TaskBlockViewModels.Remove(vm);
                Workspace.TaskBlocks.Remove(block);

                // Видаляємо з БД
                _dataManager.RemoveTaskBlock(block);
            }
        }

        private void DeleteAllTaskBlocks(object parameter)
        {
            // Створюємо копію списку, щоб уникнути проблем при видаленні
            var blocksToDelete = TaskBlockViewModels.ToList();

            foreach (var vm in blocksToDelete)
            {
                vm.BlockDeleted -= OnBlockDeleted;
                _dataManager.RemoveTaskBlock(vm.TaskBlock);
            }

            TaskBlockViewModels.Clear();
            Workspace.TaskBlocks.Clear();
        }
    }
}