using Newtonsoft.Json;
using NumberSystemsTrainer.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NumberSystemsTrainer.Services
{
    internal class UserService
    {
        // Загрузка всех пользователей из JSON
        public static List<User> LoadAll()
        {
            if (!File.Exists(User.StoragePath))
                return new List<User>();

            try
            {
                string json = File.ReadAllText(User.StoragePath);
                return JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
            }
            catch (IOException)
            {
                throw new IOException("Не удалось прочитать файл пользователей. Попробуйте снова.");
            }
            catch (JsonException)
            {
                throw new JsonException("Файл пользователей повреждён. Обратитесь к администратору.");
            }
        }

        // Проверка существования почты
        public static bool EmailExists(string email)
        {
            var users = LoadAll();
            return users.Any(u => u.email.ToLower() == email.ToLower());
        }

        // Поиск пользователя по почте
        public static User FindByEmail(string email)
        {
            var users = LoadAll();
            return users.FirstOrDefault(u => u.email.ToLower() == email.ToLower());
        }

        // Сохранение нового пользователя
        public static void Save(User newUser)
        {
            var users = LoadAll();

            int maxId = users.Count > 0 ? users.Max(u => u.id) : 0;
            newUser.id = maxId + 1;

            users.Add(newUser);

            try
            {
                string json = JsonConvert.SerializeObject(users, Formatting.Indented);
                File.WriteAllText(User.StoragePath, json);
            }
            catch (IOException)
            {
                throw new IOException("Не удалось сохранить данные. Проверьте права доступа к файлу.");
            }
        }
    }
}