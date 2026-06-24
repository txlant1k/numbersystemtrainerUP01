using NumberSystemsTrainer.Models;
using NumberSystemsTrainer.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace NumberSystemsTrainer.Views
{
    /// <summary>
    /// Страница авторизации пользователя
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия кнопки входа в систему
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Параметры события</param>
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Проверка корректности введенных данных перед входом
            if (Validate_Data())
            {
                MessageBox.Show("Добро пожаловать!", "Вход успешен!", MessageBoxButton.OK, MessageBoxImage.Information);
                // Переход на главное меню после успешной авторизации
                MainWindow.FrameObject.Navigate(new MenuPage());
            }
        }

        /// <summary>
        /// Возврат на стартовую страницу
        /// </summary>
        private void Back_Click(object sender, RoutedEventArgs e) =>
            MainWindow.FrameObject.Navigate(new StartPage());

        /// <summary>
        /// Переход на страницу регистрации
        /// </summary>
        private void GoToRegister_Click(object sender, RoutedEventArgs e) =>
            MainWindow.FrameObject.Navigate(new RegisterPage());

        /// <summary>
        /// Выполняется при загрузке страницы. Настраивает заголовок окна.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Получение ссылки на главное окно приложения
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                // Создание кнопки возврата в заголовке окна
                Button backButton = new Button { Content = "← Назад" };
                backButton.Style = (Style)this.FindResource("BackButtonStyle");
                // Навигация назад в истории страниц
                backButton.Click += (s, args) =>
                {
                    if (this.NavigationService.CanGoBack)
                        this.NavigationService.GoBack();
                };
                // Размещение кнопки в области заголовка главного окна
                mainWindow.Header_content.Content = backButton;
            }
        }

        /// <summary>
        /// Проверка введенных учетных данных пользователя
        /// </summary>
        /// <returns>true - данные корректны, false - данные неверны</returns>
        private bool Validate_Data()
        {
            // Получение email из поля ввода
            string currentEmail = EmailInput.Text.Trim();

            // Определение, какое поле пароля активно (скрытое или видимое)
            string currentPassword = HiddenPasswordInput.Visibility == Visibility.Visible
                ? HiddenPasswordInput.Password
                : RevealedPasswordInput.Text;

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(currentEmail) || string.IsNullOrEmpty(currentPassword))
            {
                MessageBox.Show("Поля «Почта» и «Пароль» не могут быть пустыми!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            try
            {
                // Поиск пользователя по email в базе данных
                User foundUser = UserService.FindByEmail(currentEmail);

                // Если пользователь найден, проверяем пароль
                if (foundUser != null)
                {
                    // Хеширование введенного пароля с использованием соли из базы
                    string hash = CryptoService.Hashpassword(currentPassword, foundUser.salt);
                    // Сравнение хешей (введенного и сохраненного в базе)
                    if (hash == foundUser.passwordHash)
                    {
                        // Сохранение ID текущего пользователя в сессии
                        UserSession.CurrentUserId = foundUser.id;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Отображение ошибки при работе с базой данных
                MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Сообщение о неверных учетных данных
            MessageBox.Show("Почта или пароль введены неверно!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }

        /// <summary>
        /// Переключение видимости пароля (показать/скрыть)
        /// </summary>
        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            // Если пароль скрыт - показываем его
            if (HiddenPasswordInput.Visibility == Visibility.Visible)
            {
                // Копирование пароля из скрытого поля в видимое
                RevealedPasswordInput.Text = HiddenPasswordInput.Password;
                // Скрываем поле с маскировкой
                HiddenPasswordInput.Visibility = Visibility.Collapsed;
                // Показываем поле с открытым текстом
                RevealedPasswordInput.Visibility = Visibility.Visible;
                // Меняем иконку кнопки на "закрытый глаз"
                TogglePasswordButton.Content = "❌";
                // Устанавливаем фокус в видимое поле и перемещаем курсор в конец
                RevealedPasswordInput.Focus();
                RevealedPasswordInput.CaretIndex = RevealedPasswordInput.Text.Length;
            }
            else // Если пароль виден - скрываем его
            {
                // Копирование пароля из видимого поля в скрытое
                HiddenPasswordInput.Password = RevealedPasswordInput.Text;
                // Скрываем поле с открытым текстом
                RevealedPasswordInput.Visibility = Visibility.Collapsed;
                // Показываем поле с маскировкой
                HiddenPasswordInput.Visibility = Visibility.Visible;
                // Меняем иконку кнопки на "открытый глаз"
                TogglePasswordButton.Content = "👁";
                // Устанавливаем фокус в скрытое поле
                HiddenPasswordInput.Focus();
            }
        }
    }
}