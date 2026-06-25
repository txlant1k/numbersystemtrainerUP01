using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace NumberSystemsTrainer.Models
{
    /// <summary>
    /// Представляет модель пользователя системы.
    /// Содержит учетные данные и статический метод для получения пути к файлу хранения.
    /// </summary>
    internal class User
    {
        /// <summary>Адрес электронной почты пользователя (используется как логин)</summary>
        public string email { get; set; }

        /// <summary>Хеш пароля пользователя (сохраняется в БД)</summary>
        public string passwordHash { get; set; }

        /// <summary>Соль для хеширования пароля (усиливает безопасность)</summary>
        public string salt { get; set; }

        /// <summary>Уникальный идентификатор пользователя в системе</summary>
        public int id { get; set; }

        /// <summary>
        /// Получает полный путь к файлу Users.json для хранения данных пользователей.
        /// Путь вычисляется относительно папки исполняемого файла.
        /// </summary>
        public static string StoragePath
        {
            get
            {
                // Получаем директорию, где находится исполняемый файл (.exe)
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;

                // Поднимаемся на два уровня вверх от папки Debug/Release к корню проекта
                // (..\..\ — переход из bin\Debug\ в корневую папку проекта)
                string projectDir = Path.GetFullPath(Path.Combine(exeDir, @"..\..\"));

                // Формируем путь к папке data в корне проекта
                string folderPath = Path.Combine(projectDir, "data");

                // Возвращаем полный путь к файлу Users.json
                return Path.Combine(folderPath, "Users.json");
            }
        }
    }
}