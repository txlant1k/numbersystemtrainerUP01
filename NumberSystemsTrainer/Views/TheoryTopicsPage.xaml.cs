using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NumberSystemsTrainer.Models;

namespace NumberSystemsTrainer.Views
{
    /// <summary>
    /// Страница со списком доступных тем теории.
    /// Позволяет выбрать тему для изучения.
    /// </summary>
    public partial class TheoryTopicsPage : Page
    {
        private bool _isNavigating; // Флаг предотвращает повторные нажатия во время навигации

        /// <summary>
        /// Инициализирует новый экземпляр страницы списка тем.
        /// </summary>
        public TheoryTopicsPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Выполняется при загрузке страницы.
        /// Загружает список тем и настраивает кнопку возврата.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Параметры события</param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTheoriesFromJson();
            SetupBackButton("← Назад", () => MainWindow.FrameObject?.Navigate(new MenuPage()));
        }

        /// <summary>
        /// Загружает все темы из JSON-файла и отображает их в списке.
        /// </summary>
        private void LoadTheoriesFromJson()
        {
            try
            {
                // Устанавливаем источник данных для ListBox
                TopicsListBox.ItemsSource = TheoryDataLoader.LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки теории: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обрабатывает клик по элементу списка тем.
        /// Выполняет переход на страницу содержимого выбранной темы.
        /// </summary>
        /// <param name="sender">Элемент Border, содержащий данные темы</param>
        /// <param name="e">Параметры события мыши</param>
        private void Topic_Click(object sender, MouseButtonEventArgs e)
        {
            // Защита от множественных кликов во время навигации
            if (_isNavigating) return;

            // Получаем данные темы из контекста элемента
            var border = sender as FrameworkElement;
            var topic = border?.DataContext as TheoryItem;

            if (topic == null) return;

            // Блокируем повторные клики и выполняем навигацию
            _isNavigating = true;
            MainWindow.FrameObject?.Navigate(new TheoryContentPage(topic.Id));
            _isNavigating = false;
        }

        /// <summary>
        /// Настраивает кнопку возврата в заголовке главного окна.
        /// </summary>
        /// <param name="content">Текст кнопки</param>
        /// <param name="navigateAction">Действие при нажатии</param>
        private void SetupBackButton(string content, Action navigateAction)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow == null) return;

            var backButton = new Button { Content = content };
            backButton.Style = (Style)FindResource("BackButtonStyle");
            backButton.Click += (s, args) => navigateAction();
            mainWindow.Header_content.Content = backButton;
        }
    }
}