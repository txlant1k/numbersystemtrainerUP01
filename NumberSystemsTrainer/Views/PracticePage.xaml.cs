using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;
using NumberSystemsTrainer.Models;
using NumberSystemsTrainer.Services;

namespace NumberSystemsTrainer.Views
{
    public class QuestionItem
    {
        public int TopicId { get; set; }
        public string QuestionText { get; set; }
        public List<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
    }

    public partial class PracticePage : Page
    {
        private int _topicId;
        private List<QuestionItem> _activeQuestions = new List<QuestionItem>();
        private int _currentQuestionIndex = 0;
        private int _score = 0;

        public PracticePage() : this(1) { }

        public PracticePage(int topicId)
        {
            InitializeComponent();
            _topicId = topicId;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadQuestionsFromJson();
            DisplayQuestion();
            SetupHeaderButtons();
        }

        private void LoadQuestionsFromJson()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "questions.json");

                if (File.Exists(filePath))
                {
                    string jsonString = File.ReadAllText(filePath);
                    var allQuestions = JsonConvert.DeserializeObject<List<QuestionItem>>(jsonString);

                    if (allQuestions != null)
                        _activeQuestions = allQuestions.Where(q => q.TopicId == _topicId).ToList();

                    if (_activeQuestions.Count == 0)
                        MessageBox.Show($"Для темы №{_topicId} вопросы не найдены!", "Внимание",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show($"Файл не найден по пути: {filePath}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка парсинга JSON: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisplayQuestion()
        {
            if (_activeQuestions != null && _currentQuestionIndex < _activeQuestions.Count)
            {
                TxtQuestionProgress.Text = $"Вопрос {_currentQuestionIndex + 1} из {_activeQuestions.Count}";

                QuestionItem currentQuestion = _activeQuestions[_currentQuestionIndex];
                TxtQuestionText.Text = currentQuestion.QuestionText;

                for (int i = 0; i < AnswersContainer.Children.Count; i++)
                {
                    if (AnswersContainer.Children[i] is Button btn)
                    {
                        if (i < currentQuestion.Options.Count)
                        {
                            btn.Visibility = Visibility.Visible;
                            btn.Content = currentQuestion.Options[i];
                        }
                        else
                        {
                            btn.Visibility = Visibility.Collapsed;
                        }
                    }
                }
            }
            else
            {
                // Все вопросы пройдены — показываем результаты
                QuestionCard.Visibility = Visibility.Collapsed;
                ResultCard.Visibility = Visibility.Visible;

                int totalCount = _activeQuestions != null ? _activeQuestions.Count : 0;
                TxtQuestionProgress.Text = "Тест пройден!";

                // Определяем оценку
                string grade = GetGrade(_score, totalCount);
                TxtFinalScore.Text = $"Ваш результат: {_score} из {totalCount}\nОценка: {grade}";

                // Плохой результат — не сохраняем, советуем повторить теорию
                if (_score <= 2)
                {
                    MessageBox.Show(
                        $"Вы набрали {_score} из {totalCount}.\n\nРезультат не засчитан — нужно минимум 3 правильных ответа.\nРекомендуем повторить теорию и попробовать снова.",
                        "Недостаточный результат",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Нормальный и хороший результат — проверяем, есть ли уже лучший
                if (UserSession.CurrentUserId != -1 && totalCount > 0)
                {
                    UserStats stats = StatsService.GetOrCreateStats(UserSession.CurrentUserId);

                    // Проверяем, было ли уже засчитано нормальное прохождение
                    bool alreadyPassed = stats.maxTestRightAnswers >= 3;

                    if (alreadyPassed)
                    {
                        // Спрашиваем, хочет ли перезаписать
                        var result = MessageBox.Show(
                            $"Вы уже проходили этот тест.\nЛучший результат: {stats.maxTestRightAnswers} из {stats.maxTestTotalQuestions}.\n\nХотите заменить его на текущий ({_score} из {totalCount})?\nСтарые данные по этой теме будут удалены.",
                            "Результат уже засчитан",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (result == MessageBoxResult.No)
                            return;

                        // Стираем старые данные темы перед перезаписью
                        switch (_topicId)
                        {
                            case 1:
                                stats.binaryRightAnswers = 0;
                                stats.binaryTotalQuestions = 0;
                                break;
                            case 2:
                                stats.hexRightAnswers = 0;
                                stats.hexTotalQuestions = 0;
                                break;
                            case 3:
                                stats.octRightAnswers = 0;
                                stats.octTotalQuestions = 0;
                                break;
                            case 4:
                                stats.tetrRightAnswers = 0;
                                stats.tetrTotalQuestions = 0;
                                break;
                            case 5:
                                stats.binalgRightAnswers = 0;
                                stats.binalgTotalQuestions = 0;
                                break;
                        }

                        // Сбрасываем общую статистику практики для перерасчёта
                        stats.totalRightTestAnswers -= stats.maxTestRightAnswers;
                        stats.totalTestQuestionsAnwered -= stats.maxTestTotalQuestions;
                    }

                    // Сохраняем новый результат
                    stats.totalRightTestAnswers += _score;
                    stats.totalTestQuestionsAnwered += totalCount;

                    if (_score > stats.maxTestRightAnswers)
                    {
                        stats.maxTestRightAnswers = _score;
                        stats.maxTestTotalQuestions = totalCount;
                    }

                    // Обновляем статистику по теме
                    switch (_topicId)
                    {
                        case 1:
                            stats.binaryRightAnswers += _score;
                            stats.binaryTotalQuestions += totalCount;
                            break;
                        case 2:
                            stats.hexRightAnswers += _score;
                            stats.hexTotalQuestions += totalCount;
                            break;
                        case 3:
                            stats.octRightAnswers += _score;
                            stats.octTotalQuestions += totalCount;
                            break;
                        case 4:
                            stats.tetrRightAnswers += _score;
                            stats.tetrTotalQuestions += totalCount;
                            break;
                        case 5:
                            stats.binalgRightAnswers += _score;
                            stats.binalgTotalQuestions += totalCount;
                            break;
                    }

                    StatsService.SaveStats(stats);
                }
            }
        }

        /// <summary>
        /// Возвращает текстовую оценку по количеству правильных ответов.
        /// </summary>
        private static string GetGrade(int score, int total)
        {
            if (total == 0) return "—";

            switch (score)
            {
                case 5: return "⭐ Отлично";
                case 4: return "👍 Хорошо";
                case 3: return "📖 Удовлетворительно";
                default: return "❌ Плохо — результат не засчитан";
            }
        }

        private void AnswerButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null && _activeQuestions.Count > 0 && _currentQuestionIndex < _activeQuestions.Count)
            {
                string chosenAnswer = clickedButton.Content.ToString();
                string correctAnswer = _activeQuestions[_currentQuestionIndex].CorrectAnswer;

                if (chosenAnswer == correctAnswer)
                    _score++;

                _currentQuestionIndex++;
                DisplayQuestion();
            }
        }

        private void SetupHeaderButtons()
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow == null) return;

            var backStyle = FindResource("BackButtonStyle") as Style;
            var headerPanel = new StackPanel { Orientation = Orientation.Horizontal };

            var backToTheoryBtn = new Button { Content = "← Теория", Margin = new Thickness(0, 0, 10, 0) };
            if (backStyle != null) backToTheoryBtn.Style = backStyle;
            backToTheoryBtn.Click += BackToTheory_Click;

            var backToTopicsBtn = new Button { Content = "← Темы" };
            if (backStyle != null) backToTopicsBtn.Style = backStyle;
            backToTopicsBtn.Click += BackToTopics_Click;

            headerPanel.Children.Add(backToTheoryBtn);
            headerPanel.Children.Add(backToTopicsBtn);
            mainWindow.Header_content.Content = headerPanel;
        }

        private void BackToTheory_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
                MainWindow.FrameObject.Navigate(new TheoryContentPage(_topicId, theoryAlreadyRead: true));
        }

        private void BackToTopics_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
                MainWindow.FrameObject.Navigate(new TheoryTopicsPage());
        }

        private void ToMenu_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
                MainWindow.FrameObject.Navigate(new MenuPage());
        }
    }
}