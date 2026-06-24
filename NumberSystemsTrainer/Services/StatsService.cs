using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using NumberSystemsTrainer.Models;

namespace NumberSystemsTrainer.Services
{
    internal static class StatsService
    {
        // Получить статистику пользователя или создать новую, если её нет
        public static UserStats GetOrCreateStats(int userId)
        {
            List<UserStats> allStats = new List<UserStats>();

            // Проверяем, существует ли файл, если да — считываем
            if (File.Exists(UserStats.UserStatsPath))
            {
                string json = File.ReadAllText(UserStats.UserStatsPath);
                allStats = JsonConvert.DeserializeObject<List<UserStats>>(json) ?? new List<UserStats>();
            }
            else
            {
                // Если файла нет, убедимся, что папка "data" существует
                string directory = Path.GetDirectoryName(UserStats.UserStatsPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }

            // Ищем статистику конкретного пользователя по Id
            UserStats userStats = allStats.FirstOrDefault(s => s.Id == userId);

            // Если пользователь зашел первый раз — генерируем ему чистую статистику
            if (userStats == null)
            {
                userStats = new UserStats { Id = userId };
                allStats.Add(userStats);

                // Сразу сохраняем структуру в файл
                SaveAll(allStats);
            }

            return userStats;
        }

        // Сохранить обновленную статистику пользователя
        public static void SaveStats(UserStats updatedStats)
        {
            List<UserStats> allStats = new List<UserStats>();

            if (File.Exists(UserStats.UserStatsPath))
            {
                string json = File.ReadAllText(UserStats.UserStatsPath);
                allStats = JsonConvert.DeserializeObject<List<UserStats>>(json) ?? new List<UserStats>();
            }

            // Находим индекс старой записи
            int index = allStats.FindIndex(s => s.Id == updatedStats.Id);
            if (index != -1)
            {
                allStats[index] = updatedStats; // Обновляем данные
            }
            else
            {
                allStats.Add(updatedStats); // На всякий случай добавляем, если не нашли
            }

            SaveAll(allStats);
        }
        public static string GetGrade(int right, int total)
        {
            if (total == 0) return "—";
            switch (right)
            {
                case 5: return "⭐ Отлично";
                case 4: return "👍 Хорошо";
                case 3: return "📖 Удовл.";
                default: return "❌ Плохо";
            }
        }
        // Вспомогательный метод для записи в JSON
        private static void SaveAll(List<UserStats> list)
        {
            string updatedJson = JsonConvert.SerializeObject(list, Formatting.Indented);
            File.WriteAllText(UserStats.UserStatsPath, updatedJson);
        }
    }
}