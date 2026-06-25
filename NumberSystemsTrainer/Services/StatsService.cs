using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using NumberSystemsTrainer.Models;

namespace NumberSystemsTrainer.Services
{
    /// <summary>
    /// Предоставляет методы для работы со статистикой пользователей.
    /// Выполняет загрузку, сохранение и обновление данных в файле userStats.json.
    /// </summary>
    internal static class StatsService
    {
        /// <summary>
        /// Получает статистику пользователя или создает новую запись, если она отсутствует.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <returns>Объект статистики пользователя</returns>
        public static UserStats GetOrCreateStats(int userId)
        {
            List<UserStats> allStats = new List<UserStats>();

            // Проверяем существование файла со статистикой
            if (File.Exists(UserStats.UserStatsPath))
            {
                string json = File.ReadAllText(UserStats.UserStatsPath);
                allStats = JsonConvert.DeserializeObject<List<UserStats>>(json) ?? new List<UserStats>();
            }
            else
            {
                // Если файл отсутствует, создаем папку data
                string directory = Path.GetDirectoryName(UserStats.UserStatsPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }

            // Ищем статистику конкретного пользователя по Id
            UserStats userStats = allStats.FirstOrDefault(s => s.Id == userId);

            // Если пользователь заходит первый раз — создаем чистую статистику
            if (userStats == null)
            {
                userStats = new UserStats { Id = userId };
                allStats.Add(userStats);

                // Сохраняем обновленный список в файл
                SaveAll(allStats);
            }

            return userStats;
        }

        /// <summary>
        /// Сохраняет обновленную статистику пользователя в файл.
        /// </summary>
        /// <param name="updatedStats">Обновленный объект статистики</param>
        public static void SaveStats(UserStats updatedStats)
        {
            List<UserStats> allStats = new List<UserStats>();

            // Загружаем текущий список статистики из файла
            if (File.Exists(UserStats.UserStatsPath))
            {
                string json = File.ReadAllText(UserStats.UserStatsPath);
                allStats = JsonConvert.DeserializeObject<List<UserStats>>(json) ?? new List<UserStats>();
            }

            // Находим индекс существующей записи пользователя
            int index = allStats.FindIndex(s => s.Id == updatedStats.Id);
            if (index != -1)
            {
                // Обновляем существующую запись
                allStats[index] = updatedStats;
            }
            else
            {
                // На всякий случай добавляем новую запись, если пользователь не найден
                allStats.Add(updatedStats);
            }

            // Сохраняем обновленный список в файл
            SaveAll(allStats);
        }

        /// <summary>
        /// Получает текстовую оценку на основе количества правильных ответов из 5.
        /// Используется для быстрой визуальной оценки результатов теста.
        /// </summary>
        /// <param name="right">Количество правильных ответов</param>
        /// <param name="total">Общее количество вопросов</param>
        /// <returns>Строковая оценка с эмодзи</returns>
        public static string GetGrade(int right, int total)
        {
            if (total == 0) return "—"; // Нет данных

            switch (right)
            {
                case 5: return "⭐ Отлично";
                case 4: return "👍 Хорошо";
                case 3: return "📖 Удовл.";
                default: return "❌ Плохо";
            }
        }

        /// <summary>
        /// Вспомогательный метод для записи всего списка статистики в JSON-файл.
        /// </summary>
        /// <param name="list">Список объектов статистики</param>
        private static void SaveAll(List<UserStats> list)
        {
            // Сериализуем список в JSON с отступами для удобочитаемости
            string updatedJson = JsonConvert.SerializeObject(list, Formatting.Indented);
            // Записываем в файл
            File.WriteAllText(UserStats.UserStatsPath, updatedJson);
        }
    }
}