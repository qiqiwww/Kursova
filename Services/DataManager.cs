using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using TaskManager5.Models;
using TaskManager5.Services;

namespace TaskManager5.Services
{
    /// <summary>
    /// Менеджер даних - керує збереженням та зв'язком з JSON сховищем
    /// </summary>
    public class DataManager
    {
        private readonly JsonStorageService _storage;
        private readonly Dictionary<Workspace, long> _workspaceIds;
        private readonly Dictionary<TaskBlock, long> _taskBlockIds;
        private readonly Dictionary<TaskStep, long> _taskStepIds;
        private readonly long _currentUserId;

        public DataManager(long userId)
        {
            _storage = new JsonStorageService();
            _workspaceIds = new Dictionary<Workspace, long>();
            _taskBlockIds = new Dictionary<TaskBlock, long>();
            _taskStepIds = new Dictionary<TaskStep, long>();
            _currentUserId = userId;
        }

        // Завантаження усіх даних для поточного користувача
        public List<Workspace> LoadData()
        {
            var workspaces = new List<Workspace>();
            var loadedWorkspaces = _storage.LoadAllWorkspaces(_currentUserId);

            foreach (var (workspace, workspaceId) in loadedWorkspaces)
            {
                _workspaceIds[workspace] = workspaceId;

                // Завантажуємо TaskBlocks
                var blocks = _storage.LoadTaskBlocksForWorkspace(workspaceId, _currentUserId);
                foreach (var (block, blockId) in blocks)
                {
                    _taskBlockIds[block] = blockId;

                    // Завантажуємо Steps
                    var steps = _storage.LoadStepsForTaskBlock(blockId, _currentUserId);
                    foreach (var (step, stepId) in steps)
                    {
                        _taskStepIds[step] = stepId;
                        block.Steps.Add(step);
                        step.PropertyChanged += (s, e) => OnTaskStepChanged(step, e);
                    }

                    // Ініціалізуємо підписки на кроки для відстеження виконання
                    block.InitializeStepSubscriptions();

                    workspace.TaskBlocks.Add(block);
                    SubscribeToTaskBlock(workspace, block);
                }

                // Підписуємося на зміни Workspace
                workspace.PropertyChanged += (s, e) => OnWorkspaceChanged(workspace, e);
                workspace.TaskBlocks.CollectionChanged += (s, e) => OnTaskBlocksCollectionChanged(workspace, e);

                workspaces.Add(workspace);
            }

            return workspaces;
        }

        // Додавання нового Workspace
        public void AddWorkspace(Workspace workspace)
        {
            long id = _storage.SaveWorkspace(workspace, _currentUserId);
            _workspaceIds[workspace] = id;

            workspace.PropertyChanged += (s, e) => OnWorkspaceChanged(workspace, e);
            workspace.TaskBlocks.CollectionChanged += (s, e) => OnTaskBlocksCollectionChanged(workspace, e);
        }

        // Видалення Workspace
        public void RemoveWorkspace(Workspace workspace)
        {
            if (_workspaceIds.TryGetValue(workspace, out long id))
            {
                _storage.DeleteWorkspace(id, _currentUserId);
                _workspaceIds.Remove(workspace);
            }
        }

        // Додавання TaskBlock
        public void AddTaskBlock(Workspace workspace, TaskBlock taskBlock)
        {
            if (_workspaceIds.TryGetValue(workspace, out long workspaceId))
            {
                long blockId = _storage.SaveTaskBlock(workspaceId, taskBlock, _currentUserId);
                _taskBlockIds[taskBlock] = blockId;

                SubscribeToTaskBlock(workspace, taskBlock);

                // Зберігаємо всі кроки
                for (int i = 0; i < taskBlock.Steps.Count; i++)
                {
                    var step = taskBlock.Steps[i];
                    long stepId = _storage.SaveTaskStep(blockId, step, i, _currentUserId);
                    _taskStepIds[step] = stepId;
                    step.PropertyChanged += (s, e) => OnTaskStepChanged(step, e);
                }

                // Ініціалізуємо підписки
                taskBlock.InitializeStepSubscriptions();
            }
        }

        // Видалення TaskBlock
        public void RemoveTaskBlock(TaskBlock taskBlock)
        {
            if (_taskBlockIds.TryGetValue(taskBlock, out long id))
            {
                _storage.DeleteTaskBlock(id, _currentUserId);
                _taskBlockIds.Remove(taskBlock);

                // Видаляємо зі словників усі кроки
                foreach (var step in taskBlock.Steps.ToList())
                {
                    _taskStepIds.Remove(step);
                }
            }
        }

        // Підписка на зміни TaskBlock
        private void SubscribeToTaskBlock(Workspace workspace, TaskBlock taskBlock)
        {
            taskBlock.PropertyChanged += (s, e) => OnTaskBlockChanged(taskBlock, e);
            taskBlock.Steps.CollectionChanged += (s, e) => OnStepsCollectionChanged(taskBlock, e);

            // Підписуємося на існуючі кроки
            foreach (var step in taskBlock.Steps)
            {
                step.PropertyChanged += (s, e) => OnTaskStepChanged(step, e);
            }
        }

        // Оброблювачі змін
        private void OnWorkspaceChanged(Workspace workspace, PropertyChangedEventArgs e)
        {
            if (_workspaceIds.TryGetValue(workspace, out long id))
            {
                _storage.UpdateWorkspace(id, workspace, _currentUserId);
            }
        }

        private void OnTaskBlockChanged(TaskBlock taskBlock, PropertyChangedEventArgs e)
        {
            if (_taskBlockIds.TryGetValue(taskBlock, out long id))
            {
                _storage.UpdateTaskBlock(id, taskBlock, _currentUserId);
            }
        }

        private void OnTaskStepChanged(TaskStep step, PropertyChangedEventArgs e)
        {
            if (_taskStepIds.TryGetValue(step, out long id))
            {
                _storage.UpdateTaskStep(id, step, _currentUserId);
            }
        }

        private void OnTaskBlocksCollectionChanged(Workspace workspace, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            // Нові блоки додані - це обробляється через AddTaskBlock у WorkspaceViewModel
            // Видалені блоки - обробляються через RemoveTaskBlock
        }

        private void OnStepsCollectionChanged(TaskBlock taskBlock, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (!_taskBlockIds.TryGetValue(taskBlock, out long blockId))
                return;

            // Нові кроки
            if (e.NewItems != null)
            {
                foreach (TaskStep step in e.NewItems)
                {
                    int index = taskBlock.Steps.IndexOf(step);
                    long stepId = _storage.SaveTaskStep(blockId, step, index, _currentUserId);
                    _taskStepIds[step] = stepId;
                    step.PropertyChanged += (s, ev) => OnTaskStepChanged(step, ev);
                }
            }

            // Видалені кроки
            if (e.OldItems != null)
            {
                foreach (TaskStep step in e.OldItems)
                {
                    if (_taskStepIds.TryGetValue(step, out long stepId))
                    {
                        _storage.DeleteTaskStep(stepId, _currentUserId);
                        _taskStepIds.Remove(step);
                    }
                }
            }
        }
    }
}