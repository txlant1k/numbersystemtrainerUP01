using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace NumberSystemsTrainer.Models
{
    /// <summary>
    /// Предоставляет методы для загрузки теоретических материалов из JSON-файла.
    /// </summary>
    public static class TheoryDataLoader
    {
        /// <summary>
        /// Загружает все темы теории из файла thories.json.
        /// </summary>
        /// <returns>Список объектов TheoryItem</returns>
        /// <exception cref="FileNotFoundException">Выбрасывается, если файл не найден</exception>
        public static List<TheoryItem> LoadAll()
        {
            // Формируем путь к файлу thories.json в папке data
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "thories.json");

            // Проверяем существование файла
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл не найден по пути: {filePath}");
            }

            // Читаем JSON и десериализуем в список тем
            string jsonString = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<TheoryItem>>(jsonString) ?? new List<TheoryItem>();
        }

        /// <summary>
        /// Загружает тему теории по ее уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор темы</param>
        /// <returns>Объект TheoryItem с указанным Id, или null если не найдено</returns>
        public static TheoryItem GetById(int id)
        {
            // Загружаем все темы и возвращаем первую с совпадающим Id
            return LoadAll().FirstOrDefault(item => item.Id == id);
        }
    }
}