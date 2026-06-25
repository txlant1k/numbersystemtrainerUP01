using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace NumberSystemsTrainer.Models
{
    /// <summary>
    /// Представляет статистику пользователя по практике, тренажеру и прогрессу по темам.
    /// Хранит количество правильных ответов, серий и пройденных заданий.
    /// </summary>
    internal class UserStats
    {
        /// <summary>Идентификатор пользователя, к которому относится статистика</summary>
        public int Id { get; set; }

        /// <summary>
        /// Получает полный путь к файлу userStats.json для хранения статистики пользователей.
        /// Путь вычисляется относительно папки исполняемого файла.
        /// </summary>
        public static string UserStatsPath
        {
            get
            {
                // Получаем директорию, где находится исполняемый файл (.exe)
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;

                // Поднимаемся на два уровня вверх от папки Debug/Release к корню проекта
                string projectDir = Path.GetFullPath(Path.Combine(exeDir, @"..\..\"));

                // Формируем путь к папке data в корне проекта
                string folderPath = Path.Combine(projectDir, "data");

                // Возвращаем полный путь к файлу userStats.json
                return Path.Combine(folderPath, "userStats.json");
            }
        }

        // Блок "Практика" (тесты) 

        /// <summary>Лучший результат в тестах (количество правильных ответов)</summary>
        public int maxTestRightAnswers { get; set; }

        /// <summary>Общее количество вопросов в лучшем результате</summary>
        public int maxTestTotalQuestions { get; set; }

        /// <summary>Общее количество правильных ответов за все тесты</summary>
        public int totalRightTestAnswers { get; set; }

        /// <summary>Общее количество отвеченных вопросов за все тесты</summary>
        public int totalTestQuestionsAnwered { get; set; }

        // Блок "Тренажёр" 

        /// <summary>Лучшая серия правильных ответов в тренажере</summary>
        public int bestTrainerStreak { get; set; }

        /// <summary>Текущая серия правильных ответов в тренажере</summary>
        public int currentTrainerStreak { get; set; }

        /// <summary>Общее количество правильных ответов в тренажере</summary>
        public int rightTrainerAnswer { get; set; }

        /// <summary>Общее количество пройденных тренировок</summary>
        public int countOfTrainers { get; set; }

        // Прогресс по темам

        /// <summary>Количество правильных ответов по двоичной системе</summary>
        public int binaryRightAnswers { get; set; }

        /// <summary>Общее количество вопросов по двоичной системе</summary>
        public int binaryTotalQuestions { get; set; }

        /// <summary>Количество правильных ответов по шестнадцатеричной системе</summary>
        public int hexRightAnswers { get; set; }

        /// <summary>Общее количество вопросов по шестнадцатеричной системе</summary>
        public int hexTotalQuestions { get; set; }

        /// <summary>Количество правильных ответов по восьмеричной системе</summary>
        public int octRightAnswers { get; set; }

        /// <summary>Общее количество вопросов по восьмеричной системе</summary>
        public int octTotalQuestions { get; set; }

        /// <summary>Количество правильных ответов по четверичной системе</summary>
        public int tetrRightAnswers { get; set; }

        /// <summary>Общее количество вопросов по четверичной системе</summary>
        public int tetrTotalQuestions { get; set; }

        /// <summary>Количество правильных ответов по двоичной арифметике</summary>
        public int binalgRightAnswers { get; set; }

        /// <summary>Общее количество вопросов по двоичной арифметике</summary>
        public int binalgTotalQuestions { get; set; }
    }
}