using Newtonsoft.Json;
using NumberSystemsTrainer.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NumberSystemsTrainer.Services
{
    /// <summary>
    /// Предоставляет методы для работы с пользователями: загрузка, поиск, сохранение.
    /// </summary>
    internal class UserService
    {
        /// <summary>
        /// Загружает всех пользователей из JSON-файла.
        /// </summary>
        /// <returns>Список пользователей (пустой список, если файл отсутствует)</returns>
        /// <exception cref="IOException">Выбрасывается при ошибке чтения файла</exception>
        /// <exception cref="JsonException">Выбрасывается при повреждении JSON-файла</exception>
        public static List<User> LoadAll()
        {
            // Если файл не существует, возвращаем пустой список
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

        /// <summary>
        /// Проверяет, существует ли пользователь с указанным email.
        /// </summary>
        /// <param name="email">Адрес электронной почты для проверки</param>
        /// <returns>true - если пользователь существует, false - если нет</returns>
        public static bool EmailExists(string email)
        {
            var users = LoadAll();
            // Сравнение без учета регистра для надежности
            return users.Any(u => u.email.ToLower() == email.ToLower());
        }

        /// <summary>
        /// Находит пользователя по адресу электронной почты.
        /// </summary>
        /// <param name="email">Адрес электронной почты</param>
        /// <returns>Объект User или null, если пользователь не найден</returns>
        public static User FindByEmail(string email)
        {
            var users = LoadAll();
            // Поиск без учета регистра
            return users.FirstOrDefault(u => u.email.ToLower() == email.ToLower());
        }

        /// <summary>
        /// Сохраняет нового пользователя в файл. Автоматически присваивает уникальный Id.
        /// </summary>
        /// <param name="newUser">Объект нового пользователя</param>
        /// <exception cref="IOException">Выбрасывается при ошибке записи файла</exception>
        public static void Save(User newUser)
        {
            // Загружаем всех существующих пользователей
            var users = LoadAll();

            // Генерируем новый Id (максимальный существующий + 1)
            int maxId = users.Count > 0 ? users.Max(u => u.id) : 0;
            newUser.id = maxId + 1;

            // Добавляем нового пользователя в список
            users.Add(newUser);

            try
            {
                // Сериализуем список в JSON с отступами для удобочитаемости
                string json = JsonConvert.SerializeObject(users, Formatting.Indented);
                // Записываем в файл
                File.WriteAllText(User.StoragePath, json);
            }
            catch (IOException)
            {
                throw new IOException("Не удалось сохранить данные. Проверьте права доступа к файлу.");
            }
        }
    }
}