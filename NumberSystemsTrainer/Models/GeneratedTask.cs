using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberSystemsTrainer.Models
{
    /// <summary>
    /// Представляет задание, сгенерированное для тренажера по системам счисления.
    /// Содержит условие, правильный ответ и состояние выполнения пользователем.
    /// </summary>
    public class GeneratedTask
    {
        /// <summary>Порядковый номер задания в текущей тренировке (от 1 до 10)</summary>
        public int Number { get; set; }

        /// <summary>
        /// Тип задания (1-6):
        /// 1 - Двоичная → Десятичная
        /// 2 - Десятичная → Двоичная
        /// 3 - Шестнадцатеричная → Десятичная
        /// 4 - Восьмеричная (в обе стороны)
        /// 5 - Быстрый перевод через триады/тетрады
        /// 6 - Двоичная арифметика
        /// </summary>
        public int TaskType { get; set; }

        /// <summary>Текст инструкции для пользователя</summary>
        public string Instruction { get; set; }

        /// <summary>Математическое выражение для отображения</summary>
        public string Expression { get; set; }

        /// <summary>Правильный ответ на задание (в строковом представлении)</summary>
        public string CorrectAnswer { get; set; }

        /// <summary>Форматированная строка с правильным ответом для отображения в обратной связи</summary>
        public string ExpressionForFeedback { get; set; }

        /// <summary>Ответ, введенный пользователем</summary>
        public string UserAnswer { get; set; } = "";

        /// <summary>Флаг, указывающий, ответил ли пользователь на задание</summary>
        public bool IsAnswered { get; set; } = false;

        /// <summary>Флаг, указывающий, правильный ли ответ дал пользователь</summary>
        public bool IsCorrect { get; set; } = false;
    }
}