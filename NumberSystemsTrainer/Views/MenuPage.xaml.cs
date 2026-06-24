using System;
using System.Windows;
using System.Windows.Controls;

namespace NumberSystemsTrainer.Views
{
    /// <summary>
    /// Главное меню приложения после авторизации пользователя.
    /// </summary>
    public partial class MenuPage : Page
    {
        /// <summary>
        /// Инициализирует новый экземпляр страницы меню.
        /// </summary>
        public MenuPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Выполняется при загрузке страницы. Настраивает кнопку выхода в заголовке окна.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Параметры события</param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;

            if (mainWindow != null)
            {
                Button logoutButton = new Button { Content = "← Выйти" };
                logoutButton.Style = (Style)this.FindResource("BackButtonStyle");

                logoutButton.Click += (s, args) =>
                {
                    var result = MessageBox.Show(
                        "Вы уверены, что хотите выйти из аккаунта?",
                        "Подтверждение выхода",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question,
                        MessageBoxResult.No);

                    // Переходим только если пользователь нажал "Да"
                    if (result == MessageBoxResult.Yes)
                    {
                        // Сбрасываем текущего пользователя
                        UserSession.CurrentUserId = -1;

                        if (MainWindow.FrameObject != null)
                        {
                            MainWindow.FrameObject.Navigate(new StartPage());
                        }
                    }
                };

                mainWindow.Header_content.Content = logoutButton;
            }
        }

        /// <summary>
        /// Переход на страницу со списком тем теории.
        /// </summary>
        private void Theory_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
            {
                MainWindow.FrameObject.Navigate(new TheoryTopicsPage());
            }
        }

        /// <summary>
        /// Переход на страницу тренировочных заданий.
        /// </summary>
        private void Trainer_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
            {
                MainWindow.FrameObject.Navigate(new TrainerPage());
            }
        }

        /// <summary>
        /// Переход на страницу статистики пользователя.
        /// </summary>
        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
            {
                MainWindow.FrameObject.Navigate(new StatisticsPage());
            }
        }
    }
}