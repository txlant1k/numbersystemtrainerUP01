using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace NumberSystemsTrainer.Models
{
    public static class TheoryDataLoader
    {
        public static List<TheoryItem> LoadAll()
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "thories.json");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл не найден по пути: {filePath}");
            }

            string jsonString = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<TheoryItem>>(jsonString) ?? new List<TheoryItem>();
        }

        public static TheoryItem GetById(int id)
        {
            return LoadAll().FirstOrDefault(item => item.Id == id);
        }
    }
}
