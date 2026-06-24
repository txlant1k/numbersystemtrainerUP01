using NumberSystemsTrainer.Models;
using NumberSystemsTrainer.Services;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace NumberSystemsTrainer.Views
{
    /// <summary>
    /// Страница регистрации нового пользователя.
    /// </summary>
    public partial class RegisterPage : Page
    {
        /// <summary>
        /// Инициализирует новый экземпляр страницы регистрации.
        /// </summary>
        public RegisterPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки регистрации.
        /// Проверяет данные, создает пользователя и сохраняет в базу.
        /// </summary>
        /// <param name="sender">Кнопка "Зарегистрироваться"</param>
        /// <param name="e">Параметры события</param>
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (Validate_Email() && Validate_Password())
            {
                try
                {
                    string password = HiddenPasswordInput.Visibility == Visibility.Visible
                        ? HiddenPasswordInput.Password
                        : RevealedPasswordInput.Text;

                    string salt = CryptoService.GenerateSalt();

                    User newUser = new User
                    {
                        email = LoginInput.Text.Trim(),
                        salt = salt,
                        passwordHash = CryptoService.Hashpassword(password, salt)
                    };

                    // Сохраняем пользователя
                    UserService.Save(newUser);
                    UserSession.CurrentUserId = newUser.id;

                    MessageBox.Show("Регистрация прошла успешно!",
                                    "Успех!",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);

                    // Переходим в главное меню
                    if (MainWindow.FrameObject != null)
                        MainWindow.FrameObject.Navigate(new MenuPage());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Переход на страницу входа.
        /// </summary>
        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
                MainWindow.FrameObject.Navigate(new LoginPage());
        }

        /// <summary>
        /// Возврат на стартовую страницу.
        /// </summary>
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.FrameObject != null)
                MainWindow.FrameObject.Navigate(new StartPage());
        }

        /// <summary>
        /// Выполняется при загрузке страницы. Настраивает кнопку возврата в заголовке.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Параметры события</param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow != null)
            {
                Button backButton = new Button { Content = "← Назад" };
                backButton.Style = (Style)this.FindResource("BackButtonStyle");
                backButton.Click += (s, args) =>
                {
                    if (this.NavigationService.CanGoBack)
                        this.NavigationService.GoBack();
                };
                mainWindow.Header_content.Content = backButton;
            }
        }

        /// <summary>
        /// Проверяет корректность введенного email.
        /// </summary>
        /// <returns>true - email валидный и не занят, false - есть ошибки</returns>
        private bool Validate_Email()
        {
            string email = LoginInput.Text.Trim();

            // Проверка на пустое поле
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Поле «Электронная почта» не может быть пустым!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка формата email с помощью регулярного выражения
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            {
                MessageBox.Show("Неверный формат адреса электронной почты. \nПример: user123@example.ru", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                LoginInput.Clear();
                return false;
            }

            // Проверка, существует ли пользователь с таким email в базе
            try
            {
                if (UserService.EmailExists(email))
                {
                    MessageBox.Show("Пользователь с такой почтой уже существует!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    LoginInput.Clear();
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Проверяет сложность пароля и совпадение с подтверждением.
        /// </summary>
        /// <returns>true - пароль соответствует требованиям, false - есть ошибки</returns>
        private bool Validate_Password()
        {
            // Определяем, какое поле основного пароля активно
            string main_password = HiddenPasswordInput.Visibility == Visibility.Visible
                ? HiddenPasswordInput.Password
                : RevealedPasswordInput.Text;

            // Определяем, какое поле подтверждения пароля активно
            string repeat_password = HiddenRepeatPasswordInput.Visibility == Visibility.Visible
                ? HiddenRepeatPasswordInput.Password
                : RevealedRepeatPasswordInput.Text;

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(main_password))
            {
                MessageBox.Show("Поле «Пароль» не может быть пустым!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrEmpty(repeat_password))
            {
                MessageBox.Show("Поле «Повторите Пароль» не может быть пустым!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка длины пароля
            if (main_password.Length < 8 || main_password.Length > 20)
            {
                MessageBox.Show("Пароль должен быть не менее 8 и не более 20 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка наличия заглавной буквы
            if (!Regex.IsMatch(main_password, @"[A-ZА-ЯЁ]"))
            {
                MessageBox.Show("Пароль должен содержать хотя бы одну заглавную букву!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка наличия цифры
            if (!Regex.IsMatch(main_password, @"\d"))
            {
                MessageBox.Show("Пароль должен содержать хотя бы одну цифру!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка наличия специального символа
            if (!Regex.IsMatch(main_password, @"[\W_]"))
            {
                MessageBox.Show("Пароль должен содержать хотя бы один специальный символ (!, @, #, $, _ и т.д.)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка совпадения паролей
            if (main_password != repeat_password)
            {
                MessageBox.Show("Пароли должны совпадать!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Переключает видимость основного пароля (показать/скрыть).
        /// </summary>
        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            if (HiddenPasswordInput.Visibility == Visibility.Visible)
            {
                // Копируем пароль из скрытого поля в видимое
                RevealedPasswordInput.Text = HiddenPasswordInput.Password;
                HiddenPasswordInput.Visibility = Visibility.Collapsed;
                RevealedPasswordInput.Visibility = Visibility.Visible;
                TogglePasswordButton.Content = "❌";
                RevealedPasswordInput.Focus();
                RevealedPasswordInput.CaretIndex = RevealedPasswordInput.Text.Length;
            }
            else
            {
                // Копируем пароль из видимого поля в скрытое
                HiddenPasswordInput.Password = RevealedPasswordInput.Text;
                RevealedPasswordInput.Visibility = Visibility.Collapsed;
                HiddenPasswordInput.Visibility = Visibility.Visible;
                TogglePasswordButton.Content = "👁";
                HiddenPasswordInput.Focus();
            }
        }

        /// <summary>
        /// Переключает видимость поля подтверждения пароля (показать/скрыть).
        /// </summary>
        private void ToggleRepeatPassword_Click(object sender, RoutedEventArgs e)
        {
            if (HiddenRepeatPasswordInput.Visibility == Visibility.Visible)
            {
                // Копируем пароль из скрытого поля в видимое
                RevealedRepeatPasswordInput.Text = HiddenRepeatPasswordInput.Password;
                HiddenRepeatPasswordInput.Visibility = Visibility.Collapsed;
                RevealedRepeatPasswordInput.Visibility = Visibility.Visible;
                ToggleRepeatPasswordButton.Content = "❌";
                RevealedRepeatPasswordInput.Focus();
                RevealedRepeatPasswordInput.CaretIndex = RevealedRepeatPasswordInput.Text.Length;
            }
            else
            {
                // Копируем пароль из видимого поля в скрытое
                HiddenRepeatPasswordInput.Password = RevealedRepeatPasswordInput.Text;
                RevealedRepeatPasswordInput.Visibility = Visibility.Collapsed;
                HiddenRepeatPasswordInput.Visibility = Visibility.Visible;
                ToggleRepeatPasswordButton.Content = "👁";
                HiddenRepeatPasswordInput.Focus();
            }
        }
    }
}