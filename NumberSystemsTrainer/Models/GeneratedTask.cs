using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberSystemsTrainer.Models
{
    public class GeneratedTask
    {
        public int Number { get; set; }
        public int TaskType { get; set; }
        public string Instruction { get; set; }
        public string Expression { get; set; }
        public string CorrectAnswer { get; set; }
        public string ExpressionForFeedback { get; set; }

        // Ответ пользователя и флаги состояния
        public string UserAnswer { get; set; } = "";
        public bool IsAnswered { get; set; } = false;
        public bool IsCorrect { get; set; } = false;
    }
}
