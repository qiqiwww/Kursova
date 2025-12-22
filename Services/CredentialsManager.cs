using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TaskManager5.Services
{
    /// <summary>
    /// Менеджер для безпечного збереження облікових даних
    /// </summary>
    public static class CredentialsManager
    {
        private static readonly string CredentialsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TaskManager",
            "credentials.dat"
        );

        /// <summary>
        /// Зберегти облікові дані
        /// </summary>
        public static void SaveCredentials(string username, string password)
        {
            try
            {
                // Формуємо рядок з обліковими даними
                string credentials = $"{username}|{password}";
                byte[] data = Encoding.UTF8.GetBytes(credentials);

                // Шифруємо за допомогою DPAPI (Windows Data Protection API)
                byte[] encryptedData = ProtectedData.Protect(
                    data,
                    null,
                    DataProtectionScope.CurrentUser
                );

                // Зберігаємо у файл
                Directory.CreateDirectory(Path.GetDirectoryName(CredentialsPath));
                File.WriteAllBytes(CredentialsPath, encryptedData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Помилка збереження облікових даних: {ex.Message}");
            }
        }

        /// <summary>
        /// Завантажити збережені облікові дані
        /// </summary>
        public static (string username, string password)? LoadCredentials()
        {
            try
            {
                if (!File.Exists(CredentialsPath))
                    return null;

                // Читаємо зашифровані дані
                byte[] encryptedData = File.ReadAllBytes(CredentialsPath);

                // Розшифровуємо за допомогою DPAPI
                byte[] data = ProtectedData.Unprotect(
                    encryptedData,
                    null,
                    DataProtectionScope.CurrentUser
                );

                string credentials = Encoding.UTF8.GetString(data);
                string[] parts = credentials.Split('|');

                if (parts.Length == 2)
                {
                    return (parts[0], parts[1]);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Помилка завантаження облікових даних: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Видалити збережені облікові дані
        /// </summary>
        public static void ClearCredentials()
        {
            try
            {
                if (File.Exists(CredentialsPath))
                {
                    File.Delete(CredentialsPath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Помилка видалення облікових даних: {ex.Message}");
            }
        }

        /// <summary>
        /// Перевірити наявність збережених облікових даних
        /// </summary>
        public static bool HasSavedCredentials()
        {
            return File.Exists(CredentialsPath);
        }
    }
}