// Services/DatabaseService.cs (ОНОВЛЕНИЙ ДЛЯ ДЕДЛАЙНІВ)
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using TaskManager5.Models;

namespace TaskManager5.Services
{
    /// <summary>
    /// Сервіс для роботи з SQLite базою даних
    /// </summary>
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            // Шлях до БД у папці AppData
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dbFolder = Path.Combine(appDataPath, "TaskManager");
            Directory.CreateDirectory(dbFolder);

            string dbPath = Path.Combine(dbFolder, "tasks.db");
            _connectionString = $"Data Source={dbPath}";

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Створюємо таблиці якщо їх немає
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Workspaces (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Name TEXT NOT NULL,
                    BackgroundImagePath TEXT,
                    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS TaskBlocks (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    WorkspaceId INTEGER NOT NULL,
                    Title TEXT NOT NULL,
                    X REAL NOT NULL,
                    Y REAL NOT NULL,
                    Width REAL NOT NULL,
                    Height REAL NOT NULL,
                    Deadline TEXT,
                    FOREIGN KEY (WorkspaceId) REFERENCES Workspaces(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS TaskSteps (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TaskBlockId INTEGER NOT NULL,
                    Description TEXT NOT NULL,
                    IsCompleted INTEGER NOT NULL,
                    OrderIndex INTEGER NOT NULL,
                    Deadline TEXT,
                    FOREIGN KEY (TaskBlockId) REFERENCES TaskBlocks(Id) ON DELETE CASCADE
                );
            ";
            command.ExecuteNonQuery();
        }

        // ============ МЕТОДИ ДЛЯ КОРИСТУВАЧІВ (БЕЗ ЗМІН) ============

        public void CreateUser(string username, string passwordHash)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Users (Username, PasswordHash, CreatedAt)
                VALUES (@username, @passwordHash, @createdAt)
            ";
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@passwordHash", passwordHash);
            command.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            command.ExecuteNonQuery();
        }

        public bool UserExists(string username)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = @username";
            command.Parameters.AddWithValue("@username", username);

            long count = (long)command.ExecuteScalar();
            return count > 0;
        }

        public long? ValidateUser(string username, string passwordHash)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id FROM Users 
                WHERE Username = @username AND PasswordHash = @passwordHash
            ";
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@passwordHash", passwordHash);

            var result = command.ExecuteScalar();
            return result != null ? (long?)Convert.ToInt64(result) : null;
        }

        // ============ МЕТОДИ ДЛЯ WORKSPACE (БЕЗ ЗМІН) ============

        public long SaveWorkspace(Workspace workspace, long userId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Workspaces (UserId, Name, BackgroundImagePath)
                VALUES (@userId, @name, @bgPath);
                SELECT last_insert_rowid();
            ";
            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@name", workspace.Name);
            command.Parameters.AddWithValue("@bgPath", workspace.BackgroundImagePath ?? (object)DBNull.Value);

            return (long)command.ExecuteScalar();
        }

        public void UpdateWorkspace(long workspaceId, Workspace workspace)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Workspaces 
                SET Name = @name, BackgroundImagePath = @bgPath
                WHERE Id = @id
            ";
            command.Parameters.AddWithValue("@id", workspaceId);
            command.Parameters.AddWithValue("@name", workspace.Name);
            command.Parameters.AddWithValue("@bgPath", workspace.BackgroundImagePath ?? (object)DBNull.Value);

            command.ExecuteNonQuery();
        }

        public void DeleteWorkspace(long workspaceId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Workspaces WHERE Id = @id";
            command.Parameters.AddWithValue("@id", workspaceId);
            command.ExecuteNonQuery();
        }

        public List<(Workspace workspace, long id)> LoadAllWorkspaces(long userId)
        {
            var workspaces = new List<(Workspace, long)>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Name, BackgroundImagePath 
                FROM Workspaces 
                WHERE UserId = @userId
            ";
            command.Parameters.AddWithValue("@userId", userId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                var workspace = new Workspace
                {
                    Name = reader.GetString(1),
                    BackgroundImagePath = reader.IsDBNull(2) ? null : reader.GetString(2)
                };

                workspaces.Add((workspace, id));
            }

            return workspaces;
        }

        // ============ МЕТОДИ ДЛЯ TASKBLOCK (З ДЕДЛАЙНАМИ) ============

        public long SaveTaskBlock(long workspaceId, TaskBlock taskBlock)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO TaskBlocks (WorkspaceId, Title, X, Y, Width, Height, Deadline)
                VALUES (@wsId, @title, @x, @y, @width, @height, @deadline);
                SELECT last_insert_rowid();
            ";
            command.Parameters.AddWithValue("@wsId", workspaceId);
            command.Parameters.AddWithValue("@title", taskBlock.Title);
            command.Parameters.AddWithValue("@x", taskBlock.X);
            command.Parameters.AddWithValue("@y", taskBlock.Y);
            command.Parameters.AddWithValue("@width", taskBlock.Width);
            command.Parameters.AddWithValue("@height", taskBlock.Height);
            command.Parameters.AddWithValue("@deadline",
                taskBlock.Deadline.HasValue
                    ? taskBlock.Deadline.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : (object)DBNull.Value);

            return (long)command.ExecuteScalar();
        }

        public void UpdateTaskBlock(long taskBlockId, TaskBlock taskBlock)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE TaskBlocks 
                SET Title = @title, X = @x, Y = @y, Width = @width, Height = @height, Deadline = @deadline
                WHERE Id = @id
            ";
            command.Parameters.AddWithValue("@id", taskBlockId);
            command.Parameters.AddWithValue("@title", taskBlock.Title);
            command.Parameters.AddWithValue("@x", taskBlock.X);
            command.Parameters.AddWithValue("@y", taskBlock.Y);
            command.Parameters.AddWithValue("@width", taskBlock.Width);
            command.Parameters.AddWithValue("@height", taskBlock.Height);
            command.Parameters.AddWithValue("@deadline",
                taskBlock.Deadline.HasValue
                    ? taskBlock.Deadline.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : (object)DBNull.Value);

            command.ExecuteNonQuery();
        }

        public void DeleteTaskBlock(long taskBlockId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM TaskBlocks WHERE Id = @id";
            command.Parameters.AddWithValue("@id", taskBlockId);
            command.ExecuteNonQuery();
        }

        public List<(TaskBlock block, long id)> LoadTaskBlocksForWorkspace(long workspaceId)
        {
            var blocks = new List<(TaskBlock, long)>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Title, X, Y, Width, Height, Deadline
                FROM TaskBlocks 
                WHERE WorkspaceId = @wsId
            ";
            command.Parameters.AddWithValue("@wsId", workspaceId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long blockId = reader.GetInt64(0);
                var taskBlock = new TaskBlock
                {
                    Title = reader.GetString(1),
                    X = reader.GetDouble(2),
                    Y = reader.GetDouble(3),
                    Width = reader.GetDouble(4),
                    Height = reader.GetDouble(5),
                    Deadline = reader.IsDBNull(6)
                        ? null
                        : DateTime.Parse(reader.GetString(6))
                };

                blocks.Add((taskBlock, blockId));
            }

            return blocks;
        }

        // ============ МЕТОДИ ДЛЯ TASKSTEP (З ДЕДЛАЙНАМИ) ============

        public long SaveTaskStep(long taskBlockId, TaskStep step, int orderIndex)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO TaskSteps (TaskBlockId, Description, IsCompleted, OrderIndex, Deadline)
                VALUES (@blockId, @desc, @completed, @order, @deadline);
                SELECT last_insert_rowid();
            ";
            command.Parameters.AddWithValue("@blockId", taskBlockId);
            command.Parameters.AddWithValue("@desc", step.Description);
            command.Parameters.AddWithValue("@completed", step.IsCompleted ? 1 : 0);
            command.Parameters.AddWithValue("@order", orderIndex);
            command.Parameters.AddWithValue("@deadline",
                step.Deadline.HasValue
                    ? step.Deadline.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : (object)DBNull.Value);

            return (long)command.ExecuteScalar();
        }

        public void UpdateTaskStep(long stepId, TaskStep step)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE TaskSteps 
                SET Description = @desc, IsCompleted = @completed, Deadline = @deadline
                WHERE Id = @id
            ";
            command.Parameters.AddWithValue("@id", stepId);
            command.Parameters.AddWithValue("@desc", step.Description);
            command.Parameters.AddWithValue("@completed", step.IsCompleted ? 1 : 0);
            command.Parameters.AddWithValue("@deadline",
                step.Deadline.HasValue
                    ? step.Deadline.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : (object)DBNull.Value);

            command.ExecuteNonQuery();
        }

        public void DeleteTaskStep(long stepId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM TaskSteps WHERE Id = @id";
            command.Parameters.AddWithValue("@id", stepId);
            command.ExecuteNonQuery();
        }

        public List<(TaskStep step, long id)> LoadStepsForTaskBlock(long taskBlockId)
        {
            var steps = new List<(TaskStep, long)>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Description, IsCompleted, Deadline
                FROM TaskSteps 
                WHERE TaskBlockId = @blockId
                ORDER BY OrderIndex
            ";
            command.Parameters.AddWithValue("@blockId", taskBlockId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long stepId = reader.GetInt64(0);
                var step = new TaskStep
                {
                    Description = reader.GetString(1),
                    IsCompleted = reader.GetInt32(2) == 1,
                    Deadline = reader.IsDBNull(3)
                        ? null
                        : DateTime.Parse(reader.GetString(3))
                };

                steps.Add((step, stepId));
            }

            return steps;
        }
    }
}