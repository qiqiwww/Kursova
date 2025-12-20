using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using TaskManager5.Commands;
using TaskManager5.Models;
using TaskManager5.ViewModels;

namespace TaskManager5.ViewModels
{
    /// <summary>
    /// ViewModel для блока задачі
    /// </summary>
    public class TaskBlockViewModel : BaseViewModel
    {
        private TaskBlock _taskBlock;

        public TaskBlock TaskBlock
        {
            get => _taskBlock;
            set => SetProperty(ref _taskBlock, value);
        }

        // Команди
        public ICommand AddStepCommand { get; }
        public ICommand RemoveStepCommand { get; }
        public ICommand DeleteBlockCommand { get; }

        public TaskBlockViewModel(TaskBlock taskBlock)
        {
            TaskBlock = taskBlock;

            AddStepCommand = new RelayCommand(AddStep);
            RemoveStepCommand = new RelayCommand(RemoveStep);
            DeleteBlockCommand = new RelayCommand(DeleteBlock);
        }

        private void AddStep(object parameter)
        {
            TaskBlock.Steps.Add(new TaskStep { Description = "Новий крок" });
        }

        private void RemoveStep(object parameter)
        {
            if (parameter is TaskStep step)
            {
                TaskBlock.Steps.Remove(step);
            }
        }

        private void DeleteBlock(object parameter)
        {
            // Ця подія оброблятиметься батьківським ViewModel
            BlockDeleted?.Invoke(this, TaskBlock);
        }

        public event EventHandler<TaskBlock> BlockDeleted;
    }
}
