using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace NumberSystemsTrainer.Models
{
    internal class UserStats
    {
        public int Id { get; set; }
        public static string UserStatsPath
        {
            get
            {
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string projectDir = Path.GetFullPath(Path.Combine(exeDir, @"..\..\"));
                string folderPath = Path.Combine(projectDir, "data");

                return Path.Combine(folderPath, "userStats.json"); // Возвращаем итоговый путь
            }
        }
        // Блок "Практика"
        public int maxTestRightAnswers { get; set; }
        public int maxTestTotalQuestions { get; set; }
        public int totalRightTestAnswers { get; set; }
        public int totalTestQuestionsAnwered { get; set; }

        // Блок "Тренажёр"
        public int bestTrainerStreak { get; set; }
        public int currentTrainerStreak { get; set; }
        public int rightTrainerAnswer { get; set; }
        public int countOfTrainers { get; set; }

        // Прогресс по темам
        public int binaryRightAnswers { get; set; }
        public int binaryTotalQuestions { get; set; }
        public int hexRightAnswers { get; set; }
        public int hexTotalQuestions { get; set; }
        public int octRightAnswers { get; set; }
        public int octTotalQuestions { get; set; }
        public int tetrRightAnswers { get; set; }
        public int tetrTotalQuestions { get; set; }
        public int binalgRightAnswers { get; set; }
        public int binalgTotalQuestions { get; set; }
    }
}
