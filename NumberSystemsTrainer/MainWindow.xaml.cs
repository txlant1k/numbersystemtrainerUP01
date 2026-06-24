using System.Windows;
using System.Windows.Controls;

namespace NumberSystemsTrainer
{
    /// <summary>
    /// Главное окно приложения. Содержит фрейм для навигации между страницами.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Статическая ссылка на Frame для доступа к навигации с любой страницы.
        /// </summary>
        public static Frame FrameObject { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр главного окна.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            FrameObject = MainFrame; // Сохраняем ссылку на фрейм для статического доступа
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки закрытия окна.
        /// Запрашивает подтверждение у пользователя перед выходом из приложения.
        /// </summary>
        /// <param name="sender">Кнопка закрытия</param>
        /// <param name="e">Параметры события</param>
        private void Close_button(object sender, RoutedEventArgs e)
        {
            // Показываем диалоговое окно с подтверждением выхода
            MessageBoxResult result = MessageBox.Show(
                "Уверены, что хотите выйти?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);

            // Если пользователь подтвердил выход - завершаем приложение
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}