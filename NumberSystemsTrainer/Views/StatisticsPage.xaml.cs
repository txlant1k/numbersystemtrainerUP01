using System;
using System.Windows;
using System.Windows.Controls;
using NumberSystemsTrainer.Models;
using NumberSystemsTrainer.Services;

namespace NumberSystemsTrainer.Views
{
    public partial class StatisticsPage : Page
    {
        public StatisticsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                var backButton = new Button { Content = "← Назад" };
                backButton.Style = (Style)FindResource("BackButtonStyle");
                backButton.Click += (s, args) => MainWindow.FrameObject?.Navigate(new MenuPage());
                mainWindow.Header_content.Content = backButton;
            }

            if (UserSession.CurrentUserId == -1)
            {
                MessageBox.Show("Пользователь не авторизован. Статистика недоступна.",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserStats stats = StatsService.GetOrCreateStats(UserSession.CurrentUserId);

            // === Практика ===
            TxtCompletedTests.Text = (stats.totalTestQuestionsAnwered / 5).ToString();
            TxtBestResult.Text = $"{stats.maxTestRightAnswers} / {stats.maxTestTotalQuestions}";

            double average = stats.totalTestQuestionsAnwered > 0
                ? (double)stats.totalRightTestAnswers / stats.totalTestQuestionsAnwered * 100
                : 0;
            TxtAverageScore.Text = $"{average:F0}%";

            // === Тренажёр ===
            TxtCompletedTrainings.Text = stats.countOfTrainers.ToString();
            TxtSolvedTasks.Text = stats.rightTrainerAnswer.ToString();
            TxtBestStreak.Text = stats.bestTrainerStreak.ToString();
            TxtCurrentStreak.Text = stats.currentTrainerStreak.ToString();

            // === Прогресс по темам ===
            int binaryPct = CalcPct(stats.binaryRightAnswers, stats.binaryTotalQuestions);
            int hexPct = CalcPct(stats.hexRightAnswers, stats.hexTotalQuestions);
            int octPct = CalcPct(stats.octRightAnswers, stats.octTotalQuestions);
            int tetrPct = CalcPct(stats.tetrRightAnswers, stats.tetrTotalQuestions);
            int binalgPct = CalcPct(stats.binalgRightAnswers, stats.binalgTotalQuestions);

            TxtBinaryProgress.Text = FormatPct(binaryPct, stats.binaryTotalQuestions);
            TxtHexProgress.Text = FormatPct(hexPct, stats.hexTotalQuestions);
            TxtOctProgress.Text = FormatPct(octPct, stats.octTotalQuestions);
            TxtTetrProgress.Text = FormatPct(tetrPct, stats.tetrTotalQuestions);
            TxtBinAlgProgress.Text = FormatPct(binalgPct, stats.binalgTotalQuestions);

            // === Оценки по темам ===
            TxtBinaryGrade.Text = StatsService.GetGrade(stats.binaryRightAnswers, stats.binaryTotalQuestions);
            TxtHexGrade.Text = StatsService.GetGrade(stats.hexRightAnswers, stats.hexTotalQuestions);
            TxtOctGrade.Text = StatsService.GetGrade(stats.octRightAnswers, stats.octTotalQuestions);
            TxtTetrGrade.Text = StatsService.GetGrade(stats.tetrRightAnswers, stats.tetrTotalQuestions);
            TxtBinAlgGrade.Text = StatsService.GetGrade(stats.binalgRightAnswers, stats.binalgTotalQuestions);

            int totalPct = CalcTotalPct(binaryPct, hexPct, octPct, tetrPct, binalgPct,
                                        stats.binaryTotalQuestions, stats.hexTotalQuestions,
                                        stats.octTotalQuestions, stats.tetrTotalQuestions,
                                        stats.binalgTotalQuestions);
            TxtTotalProgress.Text = $"{totalPct}%";

            Dispatcher.InvokeAsync(() =>
            {
                SetProgressBar(BarBinary, binaryPct);
                SetProgressBar(BarHex, hexPct);
                SetProgressBar(BarOct, octPct);
                SetProgressBar(BarTetr, tetrPct);
                SetProgressBar(BarBinAlg, binalgPct);
                SetProgressBar(BarTotal, totalPct);
                SetProgressBar(BarAverageScore, (int)average);
            }, System.Windows.Threading.DispatcherPriority.Loaded);
        }

        private static int CalcPct(int right, int total)
            => total > 0 ? right * 100 / total : 0;

        private static string FormatPct(int pct, int total)
            => total > 0 ? $"{pct}%" : "—";

        private static int CalcTotalPct(int b, int h, int o, int t, int ba,
                                        int bT, int hT, int oT, int tT, int baT)
        {
            int sum = 0, count = 0;
            if (bT > 0) { sum += b; count++; }
            if (hT > 0) { sum += h; count++; }
            if (oT > 0) { sum += o; count++; }
            if (tT > 0) { sum += t; count++; }
            if (baT > 0) { sum += ba; count++; }
            return count > 0 ? sum / count : 0;
        }

        private static void SetProgressBar(Border bar, int pct)
        {
            if (bar.Parent is Border parent)
            {
                double maxWidth = parent.ActualWidth - parent.Padding.Left - parent.Padding.Right;
                bar.Width = maxWidth * pct / 100.0;
            }
        }
    }
}