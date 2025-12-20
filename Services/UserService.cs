// Services/UserService.cs
using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace TaskManager5.Services
{
    /// <summary>
    /// Сервіс для роботи з користувачами
    /// </summary>
    public class UserService
    {
        private readonly DatabaseService _db;

        public UserService()
        {
            _db = new DatabaseService();
        }

        /// <summary>
        /// Реєстрація нового користувача
        /// </summary>
        public (bool Success, string ErrorMessage) RegisterUser(string username, string password)
        {
            // Перевірка чи існує користувач
            if (UserExists(username))
            {
                return (false, "Користувач з таким логіном вже існує");
            }

            // Хешування пароля
            string passwordHash = HashPassword(password);

            // Збереження у БД
            try
            {
                _db.CreateUser(username, passwordHash);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"Помилка реєстрації: {ex.Message}");
            }
        }

        /// <summary>
        /// Аутентифікація користувача
        /// </summary>
        public long? AuthenticateUser(string username, string password)
        {
            string passwordHash = HashPassword(password);
            return _db.ValidateUser(username, passwordHash);
        }

        /// <summary>
        /// Перевірка чи існує користувач
        /// </summary>
        private bool UserExists(string username)
        {
            return _db.UserExists(username);
        }

        /// <summary>
        /// Хешування пароля з використанням SHA256
        /// </summary>
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }

    /// <summary>
    /// Статичний клас для зберігання поточної сесії користувача
    /// </summary>
    public static class UserSession
    {
        public static long CurrentUserId { get; set; }
        public static string CurrentUsername { get; set; }
    }
}
