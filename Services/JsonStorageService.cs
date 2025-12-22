using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using TaskManager5.Models;

namespace TaskManager5.Services
{
    /// <summary>
    /// Сервіс для роботи з JSON файлами
    /// </summary>
    public class JsonStorageService
    {
        private readonly string _dataFolder;
        private readonly string _usersFile;
        private readonly JsonSerializerOptions _jsonOptions;

        public JsonStorageService()
        {
            // Шлях до папки з даними у AppData
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _dataFolder = Path.Combine(appDataPath, "TaskManager");
            Directory.CreateDirectory(_dataFolder);

            _usersFile = Path.Combine(_dataFolder, "users.json");

            // Налаштування серіалізації JSON
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }

        #region Робота з користувачами

        private List<UserData> LoadUsers()
        {
            if (!File.Exists(_usersFile))
                return new List<UserData>();

            try
            {
                string json = File.ReadAllText(_usersFile);
                return JsonSerializer.Deserialize<List<UserData>>(json, _jsonOptions) ?? new List<UserData>();
            }
            catch
            {
                return new List<UserData>();
            }
        }

        private void SaveUsers(List<UserData> users)
        {
            string json = JsonSerializer.Serialize(users, _jsonOptions);
            File.WriteAllText(_usersFile, json);
        }

        public void CreateUser(string username, string passwordHash)
        {
            var users = LoadUsers();

            long newId = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;

            users.Add(new UserData
            {
                Id = newId,
                Username = username,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.Now
            });

            SaveUsers(users);
        }

        public bool UserExists(string username)
        {
            var users = LoadUsers();
            return users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public long? ValidateUser(string username, string passwordHash)
        {
            var users = LoadUsers();
            var user = users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == passwordHash);

            return user?.Id;
        }

        #endregion

        #region Робота з Workspace

        private string GetUserDataFile(long userId)
        {
            return Path.Combine(_dataFolder, $"user_{userId}_data.json");
        }

        private UserWorkspaceData LoadUserData(long userId)
        {
            string filePath = GetUserDataFile(userId);

            if (!File.Exists(filePath))
                return new UserWorkspaceData { UserId = userId, Workspaces = new List<WorkspaceData>() };

            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<UserWorkspaceData>(json, _jsonOptions)
                    ?? new UserWorkspaceData { UserId = userId, Workspaces = new List<WorkspaceData>() };
            }
            catch
            {
                return new UserWorkspaceData { UserId = userId, Workspaces = new List<WorkspaceData>() };
            }
        }

        private void SaveUserData(long userId, UserWorkspaceData data)
        {
            string filePath = GetUserDataFile(userId);
            string json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(filePath, json);
        }

        public long SaveWorkspace(Workspace workspace, long userId)
        {
            var userData = LoadUserData(userId);

            long newId = userData.Workspaces.Count > 0 ? userData.Workspaces.Max(w => w.Id) + 1 : 1;

            var workspaceData = new WorkspaceData
            {
                Id = newId,
                Name = workspace.Name,
                BackgroundImagePath = workspace.BackgroundImagePath,
                TaskBlocks = new List<TaskBlockData>()
            };

            userData.Workspaces.Add(workspaceData);
            SaveUserData(userId, userData);

            return newId;
        }

        public void UpdateWorkspace(long workspaceId, Workspace workspace, long userId)
        {
            var userData = LoadUserData(userId);
            var workspaceData = userData.Workspaces.FirstOrDefault(w => w.Id == workspaceId);

            if (workspaceData != null)
            {
                workspaceData.Name = workspace.Name;
                workspaceData.BackgroundImagePath = workspace.BackgroundImagePath;
                SaveUserData(userId, userData);
            }
        }

        public void DeleteWorkspace(long workspaceId, long userId)
        {
            var userData = LoadUserData(userId);
            userData.Workspaces.RemoveAll(w => w.Id == workspaceId);
            SaveUserData(userId, userData);
        }

        public List<(Workspace workspace, long id)> LoadAllWorkspaces(long userId)
        {
            var userData = LoadUserData(userId);
            var result = new List<(Workspace, long)>();

            foreach (var wsData in userData.Workspaces)
            {
                var workspace = new Workspace
                {
                    Name = wsData.Name,
                    BackgroundImagePath = wsData.BackgroundImagePath
                };

                result.Add((workspace, wsData.Id));
            }

            return result;
        }

        #endregion

        #region Робота з TaskBlock

        public long SaveTaskBlock(long workspaceId, TaskBlock taskBlock, long userId)
        {
            var userData = LoadUserData(userId);
            var workspace = userData.Workspaces.FirstOrDefault(w => w.Id == workspaceId);

            if (workspace == null)
                throw new InvalidOperationException("Workspace not found");

            long newId = workspace.TaskBlocks.Count > 0 ? workspace.TaskBlocks.Max(tb => tb.Id) + 1 : 1;

            var blockData = new TaskBlockData
            {
                Id = newId,
                Title = taskBlock.Title,
                X = taskBlock.X,
                Y = taskBlock.Y,
                Width = taskBlock.Width,
                Height = taskBlock.Height,
                Deadline = taskBlock.Deadline,
                Steps = new List<TaskStepData>()
            };

            workspace.TaskBlocks.Add(blockData);
            SaveUserData(userId, userData);

            return newId;
        }

        public void UpdateTaskBlock(long taskBlockId, TaskBlock taskBlock, long userId)
        {
            var userData = LoadUserData(userId);

            foreach (var workspace in userData.Workspaces)
            {
                var block = workspace.TaskBlocks.FirstOrDefault(tb => tb.Id == taskBlockId);
                if (block != null)
                {
                    block.Title = taskBlock.Title;
                    block.X = taskBlock.X;
                    block.Y = taskBlock.Y;
                    block.Width = taskBlock.Width;
                    block.Height = taskBlock.Height;
                    block.Deadline = taskBlock.Deadline;
                    SaveUserData(userId, userData);
                    return;
                }
            }
        }

        public void DeleteTaskBlock(long taskBlockId, long userId)
        {
            var userData = LoadUserData(userId);

            foreach (var workspace in userData.Workspaces)
            {
                workspace.TaskBlocks.RemoveAll(tb => tb.Id == taskBlockId);
            }

            SaveUserData(userId, userData);
        }

        public List<(TaskBlock block, long id)> LoadTaskBlocksForWorkspace(long workspaceId, long userId)
        {
            var userData = LoadUserData(userId);
            var workspace = userData.Workspaces.FirstOrDefault(w => w.Id == workspaceId);

            if (workspace == null)
                return new List<(TaskBlock, long)>();

            var result = new List<(TaskBlock, long)>();

            foreach (var blockData in workspace.TaskBlocks)
            {
                var taskBlock = new TaskBlock
                {
                    Title = blockData.Title,
                    X = blockData.X,
                    Y = blockData.Y,
                    Width = blockData.Width,
                    Height = blockData.Height,
                    Deadline = blockData.Deadline
                };

                result.Add((taskBlock, blockData.Id));
            }

            return result;
        }

        #endregion

        #region Робота з TaskStep

        public long SaveTaskStep(long taskBlockId, TaskStep step, int orderIndex, long userId)
        {
            var userData = LoadUserData(userId);

            foreach (var workspace in userData.Workspaces)
            {
                var block = workspace.TaskBlocks.FirstOrDefault(tb => tb.Id == taskBlockId);
                if (block != null)
                {
                    long newId = block.Steps.Count > 0 ? block.Steps.Max(s => s.Id) + 1 : 1;

                    var stepData = new TaskStepData
                    {
                        Id = newId,
                        Description = step.Description,
                        IsCompleted = step.IsCompleted,
                        OrderIndex = orderIndex,
                        Deadline = step.Deadline
                    };

                    block.Steps.Add(stepData);
                    SaveUserData(userId, userData);
                    return newId;
                }
            }

            throw new InvalidOperationException("TaskBlock not found");
        }

        public void UpdateTaskStep(long stepId, TaskStep step, long userId)
        {
            var userData = LoadUserData(userId);

            foreach (var workspace in userData.Workspaces)
            {
                foreach (var block in workspace.TaskBlocks)
                {
                    var stepData = block.Steps.FirstOrDefault(s => s.Id == stepId);
                    if (stepData != null)
                    {
                        stepData.Description = step.Description;
                        stepData.IsCompleted = step.IsCompleted;
                        stepData.Deadline = step.Deadline;
                        SaveUserData(userId, userData);
                        return;
                    }
                }
            }
        }

        public void DeleteTaskStep(long stepId, long userId)
        {
            var userData = LoadUserData(userId);

            foreach (var workspace in userData.Workspaces)
            {
                foreach (var block in workspace.TaskBlocks)
                {
                    block.Steps.RemoveAll(s => s.Id == stepId);
                }
            }

            SaveUserData(userId, userData);
        }

        public List<(TaskStep step, long id)> LoadStepsForTaskBlock(long taskBlockId, long userId)
        {
            var userData = LoadUserData(userId);

            foreach (var workspace in userData.Workspaces)
            {
                var block = workspace.TaskBlocks.FirstOrDefault(tb => tb.Id == taskBlockId);
                if (block != null)
                {
                    var result = new List<(TaskStep, long)>();

                    foreach (var stepData in block.Steps.OrderBy(s => s.OrderIndex))
                    {
                        var step = new TaskStep
                        {
                            Description = stepData.Description,
                            IsCompleted = stepData.IsCompleted,
                            Deadline = stepData.Deadline
                        };

                        result.Add((step, stepData.Id));
                    }

                    return result;
                }
            }

            return new List<(TaskStep, long)>();
        }

        #endregion
    }

    #region Класи даних для серіалізації

    public class UserData
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UserWorkspaceData
    {
        public long UserId { get; set; }
        public List<WorkspaceData> Workspaces { get; set; }
    }

    public class WorkspaceData
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string BackgroundImagePath { get; set; }
        public List<TaskBlockData> TaskBlocks { get; set; }
    }

    public class TaskBlockData
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public DateTime? Deadline { get; set; }
        public List<TaskStepData> Steps { get; set; }
    }

    public class TaskStepData
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public int OrderIndex { get; set; }
        public DateTime? Deadline { get; set; }
    }

    #endregion
}