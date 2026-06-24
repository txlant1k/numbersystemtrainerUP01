using System.Windows;
using System.Windows.Controls;
using NumberSystemsTrainer.Views;

namespace NumberSystemsTrainer.Views
{
    /// <summary>
    /// Стартовая страница приложения. Точка входа для неавторизованных пользователей.
    /// </summary>
    public partial class StartPage : Page
    {
        /// <summary>
        /// Инициализирует новый экземпляр стартовой страницы.
        /// </summary>
        public StartPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки "Войти".
        /// Выполняет переход на страницу авторизации.
        /// </summary>
        /// <param name="sender">Кнопка "Войти"</param>
        /// <param name="e">Параметры события</param>
        private void Login_Click(object sender, RoutedEventArgs e)
            => MainWindow.FrameObject.Navigate(new LoginPage());

        /// <summary>
        /// Обрабатывает нажатие кнопки "Зарегистрироваться".
        /// Выполняет переход на страницу регистрации.
        /// </summary>
        /// <param name="sender">Кнопка "Зарегистрироваться"</param>
        /// <param name="e">Параметры события</param>
        private void Register_Click(object sender, RoutedEventArgs e)
            => MainWindow.FrameObject.Navigate(new RegisterPage());

        /// <summary>
        /// Обрабатывает нажатие кнопки "Войти как гость".
        /// Выполняет переход в главное меню без авторизации.
        /// </summary>
        /// <param name="sender">Кнопка "Войти как гость"</param>
        /// <param name="e">Параметры события</param>
        private void Guest_Click(object sender, RoutedEventArgs e)
            => MainWindow.FrameObject.Navigate(new MenuPage());

        /// <summary>
        /// Выполняется при загрузке страницы.
        /// Очищает заголовок главного окна, так как на стартовой странице он не нужен.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Параметры события</param>
        private void StartPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Получаем ссылку на главное окно
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                // Убираем содержимое заголовка (кнопки навигации не должны отображаться)
                mainWindow.Header_content.Content = null;
            }
        }
    }
}