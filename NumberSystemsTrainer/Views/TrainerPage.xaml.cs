using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NumberSystemsTrainer.Models;
using NumberSystemsTrainer.Services;

namespace NumberSystemsTrainer.Views
{
    /// <summary>
    /// Страница тренажера для отработки навыков перевода чисел между системами счисления.
    /// Генерирует 10 случайных заданий разных типов и отслеживает прогресс пользователя.
    /// </summary>
    public partial class TrainerPage : Page
    {
        private Random _random = new Random();

        private List<GeneratedTask> _tasks = new List<GeneratedTask>(); // Список вопросов текущей тренировки
        private int _currentQuestionIndex = 0;

        private int _correctAnswersCount = 0;
        private int _wrongAnswersCount = 0;

        /// <summary>
        /// Инициализирует новый экземпляр страницы тренажера.
        /// </summary>
        public TrainerPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Выполняется при загрузке страницы.
        /// Настраивает интерфейс, генерирует задания и отображает первый вопрос.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Параметры события</param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Устанавливаем цвет прогресс-бара
            SessionProgress.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC485"));

            // Настраиваем кнопку возврата в заголовке
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                var backButton = new Button { Content = "← Назад" };
                backButton.Style = (Style)FindResource("BackButtonStyle");
                backButton.Click += Exit_Click;
                mainWindow.Header_content.Content = backButton;
            }

            GenerateAllTasks();
            DisplayCurrentTask();
        }

        /// <summary>
        /// Генерирует 10 уникальных заданий различных типов.
        /// Поддерживаются: двоичная, восьмеричная, шестнадцатеричная системы,
        /// быстрый перевод через триады/тетрады и двоичная арифметика.
        /// </summary>
        private void GenerateAllTasks()
        {
            _tasks.Clear();

            for (int i = 1; i <= 10; i++)
            {
                GeneratedTask task = new GeneratedTask { Number = i };

                // Генерируем тип задания от 1 до 6
                int type = _random.Next(1, 7);
                task.TaskType = type;

                switch (type)
                {
                    case 1: // Двоичная → Десятичная
                        {
                            int decimalNumber = _random.Next(10, 61);
                            string binaryString = Convert.ToString(decimalNumber, 2);
                            task.Instruction = "Переведите число из двоичной системы в десятичную:";
                            task.Expression = $"{binaryString}₂ = ?";
                            task.CorrectAnswer = decimalNumber.ToString();
                            task.ExpressionForFeedback = $"{binaryString}₂ = {decimalNumber}₁₀";
                        }
                        break;

                    case 2: // Десятичная → Двоичная
                        {
                            int decimalNumber = _random.Next(5, 46);
                            string binaryString = Convert.ToString(decimalNumber, 2);
                            task.Instruction = "Переведите число из десятичной системы в двоичную:";
                            task.Expression = $"{decimalNumber}₁₀ = ?";
                            task.CorrectAnswer = binaryString;
                            task.ExpressionForFeedback = $"{decimalNumber}₁₀ = {binaryString}₂";
                        }
                        break;

                    case 3: // Шестнадцатеричная → Десятичная
                        {
                            int decimalNumber = _random.Next(15, 151);
                            string hexString = Convert.ToString(decimalNumber, 16).ToUpper();
                            task.Instruction = "Переведите число из шестнадцатеричной системы в десятичную:";
                            task.Expression = $"{hexString}₁₆ = ?";
                            task.CorrectAnswer = decimalNumber.ToString();
                            task.ExpressionForFeedback = $"{hexString}₁₆ = {decimalNumber}₁₀";
                        }
                        break;

                    case 4: // Восьмеричная система (в обе стороны)
                        {
                            bool toDecimal = _random.Next(2) == 0;
                            if (toDecimal)
                            {
                                int decimalNumber = _random.Next(20, 301);
                                string octString = Convert.ToString(decimalNumber, 8);
                                task.Instruction = "Переведите число из восьмеричной системы в десятичную:";
                                task.Expression = $"{octString}₈ = ?";
                                task.CorrectAnswer = decimalNumber.ToString();
                                task.ExpressionForFeedback = $"{octString}₈ = {decimalNumber}₁₀";
                            }
                            else
                            {
                                int decimalNumber = _random.Next(20, 201);
                                string octString = Convert.ToString(decimalNumber, 8);
                                task.Instruction = "Переведите число из десятичной системы в восьмеричную:";
                                task.Expression = $"{decimalNumber}₁₀ = ?";
                                task.CorrectAnswer = octString;
                                task.ExpressionForFeedback = $"{decimalNumber}₁₀ = {octString}₈";
                            }
                        }
                        break;

                    case 5: // Быстрый перевод (Триады и Тетрады)
                        {
                            bool binaryToOther = _random.Next(2) == 0;
                            if (binaryToOther)
                            {
                                int decimalNumber = _random.Next(10, 256);
                                string binaryString = Convert.ToString(decimalNumber, 2);

                                if (_random.Next(2) == 0) // 2 → 8
                                {
                                    string octString = Convert.ToString(decimalNumber, 8);
                                    task.Instruction = "Переведите двоичное число в восьмеричную (через триады):";
                                    task.Expression = $"{binaryString}₂ = ?";
                                    task.CorrectAnswer = octString;
                                    task.ExpressionForFeedback = $"{binaryString}₂ = {octString}₈";
                                }
                                else // 2 → 16
                                {
                                    string hexString = Convert.ToString(decimalNumber, 16).ToUpper();
                                    task.Instruction = "Переведите двоичное число в шестнадцатеричную (через тетрады):";
                                    task.Expression = $"{binaryString}₂ = ?";
                                    task.CorrectAnswer = hexString;
                                    task.ExpressionForFeedback = $"{binaryString}₂ = {hexString}₁₆";
                                }
                            }
                            else
                            {
                                if (_random.Next(2) == 0) // 8 → 2
                                {
                                    int decimalNumber = _random.Next(10, 100);
                                    string octString = Convert.ToString(decimalNumber, 8);
                                    string binaryString = Convert.ToString(decimalNumber, 2);
                                    task.Instruction = "Переведите восьмеричное число в двоичное (через триады):";
                                    task.Expression = $"{octString}₈ = ?";
                                    task.CorrectAnswer = binaryString;
                                    task.ExpressionForFeedback = $"{octString}₈ = {binaryString}₂";
                                }
                                else // 16 → 2
                                {
                                    int decimalNumber = _random.Next(10, 200);
                                    string hexString = Convert.ToString(decimalNumber, 16).ToUpper();
                                    string binaryString = Convert.ToString(decimalNumber, 2);
                                    task.Instruction = "Переведите шестнадцатеричное число в двоичное (через тетрады):";
                                    task.Expression = $"{hexString}₁₆ = ?";
                                    task.CorrectAnswer = binaryString;
                                    task.ExpressionForFeedback = $"{hexString}₁₆ = {binaryString}₂";
                                }
                            }
                        }
                        break;

                    case 6: // Двоичная арифметика (сложение / вычитание)
                        {
                            bool isAddition = _random.Next(2) == 0;
                            int a = _random.Next(5, 31);
                            int b = _random.Next(5, 31);

                            string binA = Convert.ToString(a, 2);
                            string binB = Convert.ToString(b, 2);

                            if (isAddition)
                            {
                                int sum = a + b;
                                string binSum = Convert.ToString(sum, 2);
                                task.Instruction = "Выполните сложение в двоичной системе:";
                                task.Expression = $"{binA}₂ + {binB}₂ = ?";
                                task.CorrectAnswer = binSum;
                                task.ExpressionForFeedback = $"{binA}₂ + {binB}₂ = {binSum}₂";
                            }
                            else
                            {
                                // Вычитание: гарантируем a >= b, чтобы результат был неотрицательным
                                if (a < b) (a, b) = (b, a);
                                int diff = a - b;
                                string binDiff = Convert.ToString(diff, 2);
                                task.Instruction = "Выполните вычитание в двоичной системе:";
                                task.Expression = $"{Convert.ToString(a, 2)}₂ - {Convert.ToString(b, 2)}₂ = ?";
                                task.CorrectAnswer = binDiff;
                                task.ExpressionForFeedback = $"{Convert.ToString(a, 2)}₂ - {Convert.ToString(b, 2)}₂ = {binDiff}₂";
                            }
                        }
                        break;
                }

                _tasks.Add(task);
            }

            _currentQuestionIndex = 0;
        }

        /// <summary>
        /// Отображает текущий вопрос и обновляет состояние интерфейса.
        /// </summary>
        /// <summary>
        /// Отображает текущий вопрос и обновляет состояние интерфейса.
        /// </summary>
        private void DisplayCurrentTask()
        {
            if (_currentQuestionIndex < 0 || _currentQuestionIndex >= _tasks.Count) return;

            GeneratedTask currentTask = _tasks[_currentQuestionIndex];

            // Настройка текстов и счетчиков
            TxtQuestionNumber.Text = $"Вопрос {currentTask.Number} из 10";
            UpdateLiveCounters();
            TxtInstruction.Text = currentTask.Instruction;
            TxtExpression.Text = currentTask.Expression;
            TxtAnswer.Text = currentTask.UserAnswer ?? string.Empty;

            // Доступность боковых стрелок навигации
            BtnPrev.IsEnabled = _currentQuestionIndex > 0;
            BtnNext.IsEnabled = _currentQuestionIndex < _tasks.Count - 1;

            // Кнопка "Завершить тренировку" показывается ТОЛЬКО на последнем (10-м) вопросе
            BtnFinishTest.Visibility = (_currentQuestionIndex == _tasks.Count - 1)
                ? Visibility.Visible
                : Visibility.Collapsed;

            // Проверка: отвечал ли уже пользователь на этот вопрос ранее
            if (currentTask.IsAnswered)
            {
                TxtAnswer.IsEnabled = false;
                BtnCheck.IsEnabled = false;
                BtnCheck.Content = "Ответ сохранен";
                ShowFeedback(currentTask.IsCorrect, currentTask.UserAnswer, currentTask.ExpressionForFeedback);
            }
            else
            {
                TxtAnswer.IsEnabled = true;
                BtnCheck.IsEnabled = true;
                BtnCheck.Content = "Проверить ответ";
                FeedbackPanel.Visibility = Visibility.Collapsed;
                TxtAnswer.Focus();
            }
        }

        /// <summary>
        /// Отображает обратную связь о правильности ответа.
        /// </summary>
        /// <param name="isCorrect">true - ответ правильный, false - неправильный</param>
        /// <param name="userAnswer">Ответ пользователя</param>
        /// <param name="feedbackText">Текст с правильным ответом</param>
        private void ShowFeedback(bool isCorrect, string userAnswer, string feedbackText)
        {
            FeedbackPanel.Visibility = Visibility.Visible;

            if (isCorrect)
            {
                FeedbackPanel.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D4EDDA"));
                TxtFeedback.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#155724"));
                TxtFeedback.Text = $"✅ Верно! {feedbackText}";
            }
            else
            {
                FeedbackPanel.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F8D7DA"));
                TxtFeedback.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#721C24"));
                TxtFeedback.Text = $"❌ Ваш ответ: {userAnswer}. Правильно: {feedbackText}";
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки проверки ответа.
        /// Сохраняет ответ, обновляет статистику. Переход только по кнопке "Далее".
        /// </summary>
        private void CheckAnswer_Click(object sender, RoutedEventArgs e)
        {
            GeneratedTask currentTask = _tasks[_currentQuestionIndex];
            if (currentTask.IsAnswered) return;

            string userAnswer = TxtAnswer.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(userAnswer))
            {
                MessageBox.Show("Пожалуйста, введите ответ перед проверкой!",
                                "Пустое поле",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                return;
            }

            // Сохраняем ответ пользователя
            currentTask.UserAnswer = userAnswer;
            currentTask.IsAnswered = true;
            currentTask.IsCorrect = userAnswer == currentTask.CorrectAnswer;

            // Блокируем поле ввода и кнопку проверки
            TxtAnswer.IsEnabled = false;
            BtnCheck.IsEnabled = false;
            BtnCheck.Content = "Ответ сохранен";

            ShowFeedback(currentTask.IsCorrect, currentTask.UserAnswer, currentTask.ExpressionForFeedback);
            UpdateLiveCounters();

            // Сохраняем результат в статистику
            SaveSingleTaskToStats(currentTask);

            // На последнем вопросе показываем кнопку завершения
            if (_currentQuestionIndex == _tasks.Count - 1)
            {
                BtnFinishTest.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Обновляет счетчики правильных и неправильных ответов, а также прогресс-бар.
        /// </summary>
        private void UpdateLiveCounters()
        {
            int correct = _tasks.Count(t => t.IsAnswered && t.IsCorrect);
            int wrong = _tasks.Count(t => t.IsAnswered && !t.IsCorrect);

            TxtCorrectCount.Text = $"Правильно: {correct}";
            TxtWrongCount.Text = $"Ошибок: {wrong}";
            SessionProgress.Value = _tasks.Count(t => t.IsAnswered);
        }

        /// <summary>
        /// Переход к предыдущему вопросу.
        /// </summary>
        private void PrevQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (_currentQuestionIndex > 0)
            {
                _currentQuestionIndex--;
                DisplayCurrentTask();
            }
        }

        /// <summary>
        /// Переход к следующему вопросу.
        /// </summary>
        private void NextQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (_currentQuestionIndex < _tasks.Count - 1)
            {
                _currentQuestionIndex++;
                DisplayCurrentTask();
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки завершения тренировки.
        /// Проверяет наличие пропущенных вопросов и показывает предупреждение.
        /// </summary>
        /// <param name="sender">Кнопка "Завершить тренировку"</param>
        /// <param name="e">Параметры события</param>
        private void FinishTest_Click(object sender, RoutedEventArgs e)
        {
            var unansweredTasks = _tasks.Where(t => !t.IsAnswered).ToList();

            if (unansweredTasks.Count > 0)
            {
                string numbersString = string.Join(", ", unansweredTasks.Select(t => t.Number));

                var result = MessageBox.Show(
                    $"Вы пропустили задания под номерами: {numbersString}.\n\nВы действительно хотите завершить тест? (Пропущенные вопросы будут засчитаны как ошибки)",
                    "Внимание: тест не завершен",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.No)
                {
                    // Возвращаем пользователя на первый пропущенный вопрос
                    _currentQuestionIndex = unansweredTasks.First().Number - 1;
                    DisplayCurrentTask();
                    return;
                }
            }

            ShowResults();
        }

        /// <summary>
        /// Отображает результаты тренировки с оценкой и сохраняет статистику.
        /// </summary>
        private void ShowResults()
        {
            _correctAnswersCount = _tasks.Count(t => t.IsAnswered && t.IsCorrect);
            _wrongAnswersCount = _tasks.Count(t => !t.IsAnswered || !t.IsCorrect);

            SessionProgress.Value = 10;
            TxtQuestionNumber.Text = "Тренировка окончена";

            QuestionCard.Visibility = Visibility.Collapsed;
            ResultCard.Visibility = Visibility.Visible;

            TxtFinalScore.Text = $"Правильных ответов: {_correctAnswersCount} из 10";

            // Определяем эмоциональную оценку в зависимости от результата
            if (_correctAnswersCount == 10)
            {
                TxtResultEmoji.Text = "🏆";
                TxtResultTitle.Text = "Идеальный результат!";
                TxtFinalComment.Text = "Все 10 заданий решены верно. Отличная работа!";
            }
            else if (_correctAnswersCount >= 8)
            {
                TxtResultEmoji.Text = "🎉";
                TxtResultTitle.Text = "Отличный результат!";
                TxtFinalComment.Text = $"Допущено ошибок: {_wrongAnswersCount}. Совсем чуть-чуть до идеала!";
            }
            else if (_correctAnswersCount >= 5)
            {
                TxtResultEmoji.Text = "👍";
                TxtResultTitle.Text = "Неплохой результат!";
                TxtFinalComment.Text = $"Правильно: {_correctAnswersCount}, ошибок: {_wrongAnswersCount}. Есть куда расти!";
            }
            else
            {
                TxtResultEmoji.Text = "📚";
                TxtResultTitle.Text = "Нужно повторить материал";
                TxtFinalComment.Text = $"Правильно: {_correctAnswersCount} из 10. Перечитай теорию и попробуй снова!";
            }

            // Сохраняем статистику тренировки для авторизованного пользователя
            if (UserSession.CurrentUserId != -1)
            {
                UserStats stats = StatsService.GetOrCreateStats(UserSession.CurrentUserId);
                stats.countOfTrainers++;
                StatsService.SaveStats(stats);
            }
        }

        /// <summary>
        /// Сохраняет результат одного задания в статистику пользователя.
        /// Обновляет счетчики правильных ответов и серий.
        /// </summary>
        /// <param name="task">Задание для сохранения</param>
        private void SaveSingleTaskToStats(GeneratedTask task)
        {
            if (UserSession.CurrentUserId == -1) return;

            UserStats stats = StatsService.GetOrCreateStats(UserSession.CurrentUserId);

            if (task.IsCorrect)
            {
                stats.rightTrainerAnswer++;
                stats.currentTrainerStreak++;

                // Обновляем лучшую серию при необходимости
                if (stats.currentTrainerStreak > stats.bestTrainerStreak)
                    stats.bestTrainerStreak = stats.currentTrainerStreak;

                // Обновляем статистику по конкретным темам
                if (task.TaskType == 1 || task.TaskType == 2)
                {
                    stats.binaryRightAnswers++;
                    stats.binaryTotalQuestions++;
                }
                else if (task.TaskType == 4) // Восьмеричная
                {
                    stats.octRightAnswers++;
                    stats.octTotalQuestions++;
                }
                else if (task.TaskType == 5) // Быстрый перевод
                {
                    stats.binalgRightAnswers++;
                    stats.binalgTotalQuestions++;
                }
                else // Шестнадцатеричная и арифметика
                {
                    stats.hexRightAnswers++;
                    stats.hexTotalQuestions++;
                }
            }
            else
            {
                stats.currentTrainerStreak = 0;

                // Обновляем общее количество вопросов по темам (даже если ответ неверный)
                if (task.TaskType == 1 || task.TaskType == 2)
                    stats.binaryTotalQuestions++;
                else if (task.TaskType == 4) // Восьмеричная
                    stats.octTotalQuestions++;
                else if (task.TaskType == 5) // Быстрый перевод
                    stats.binalgTotalQuestions++;
                else // Шестнадцатеричная и арифметика
                    stats.hexTotalQuestions++;
            }

            StatsService.SaveStats(stats);
        }

        /// <summary>
        /// Обрабатывает нажатие клавиши Enter в поле ввода ответа.
        /// Выполняет проверку ответа.
        /// </summary>
        /// <param name="sender">Поле ввода</param>
        /// <param name="e">Параметры события клавиатуры</param>
        private void TxtAnswer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CheckAnswer_Click(BtnCheck, null);
            }
        }

        /// <summary>
        /// Возврат в главное меню.
        /// </summary>
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
                MainWindow.FrameObject.Navigate(new MenuPage());
        }
    }
}