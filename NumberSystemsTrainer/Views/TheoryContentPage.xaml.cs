using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Effects;
using NumberSystemsTrainer.Models;

namespace NumberSystemsTrainer.Views
{
    /// <summary>
    /// Страница отображения теоретического материала по выбранной теме.
    /// </summary>
    public partial class TheoryContentPage : Page
    {
        private readonly int _topicId;                      // Идентификатор темы
        private readonly bool _theoryAlreadyRead;           // Флаг, что теория уже прочитана
        private TheoryItem _currentTheme;                  // Текущий объект теории

        /// <summary>
        /// Инициализирует страницу теории для указанной темы.
        /// </summary>
        /// <param name="topicId">Идентификатор темы</param>
        /// <param name="theoryAlreadyRead">true - теория уже была прочитана ранее</param>
        public TheoryContentPage(int topicId, bool theoryAlreadyRead = false)
        {
            InitializeComponent();
            _topicId = topicId;
            _theoryAlreadyRead = theoryAlreadyRead;
        }

        /// <summary>
        /// Выполняется при загрузке страницы.
        /// Загружает тему и настраивает кнопку возврата.
        /// </summary>
        /// <param name="sender">Источник события</param>
        /// <param name="e">Параметры события</param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTheme();
            SetupBackButton();
        }

        /// <summary>
        /// Загружает данные теории из файла и отображает содержимое.
        /// Поддерживает вставку изображений через маркер [IMAGE:filename].
        /// </summary>
        private void LoadTheme()
        {
            try
            {
                // Загружаем теорию по идентификатору
                _currentTheme = TheoryDataLoader.GetById(_topicId);

                // Проверяем, найдена ли тема
                if (_currentTheme == null)
                {
                    MessageBox.Show($"Тема №{_topicId} не найдена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    MainWindow.FrameObject?.Navigate(new TheoryTopicsPage());
                    return;
                }

                // Устанавливаем заголовок
                TheoryTitle.Text = _currentTheme.Title;

                // Получаем контейнер для контента
                var container = this.FindName("ContentContainer") as StackPanel;
                if (container == null)
                {
                    MessageBox.Show("Критическая ошибка: Элемент 'ContentContainer' не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                container.Children.Clear();

                string content = _currentTheme.Content ?? "";

                // Разбиваем контент по маркерам изображений [IMAGE:filename]
                // Пример: "Текст [IMAGE:image1.png|Подпись] еще текст"
                string[] parts = content.Split(new string[] { "[IMAGE:" }, StringSplitOptions.None);

                // Добавляем первую часть как обычный текст
                if (!string.IsNullOrWhiteSpace(parts[0]))
                {
                    AddTextBlock(container, parts[0]);
                }

                // Обрабатываем все блоки с изображениями
                for (int i = 1; i < parts.Length; i++)
                {
                    string part = parts[i];
                    int closeIndex = part.IndexOf(']');

                    if (closeIndex != -1)
                    {
                        // Извлекаем информацию об изображении до закрывающей скобки
                        string imageInfo = part.Substring(0, closeIndex).Trim();
                        string remainingText = part.Substring(closeIndex + 1).Trim();

                        // Поддержка подписи: [IMAGE:filename|Подпись под картинкой]
                        string[] imageParts = imageInfo.Split('|');
                        string imageName = imageParts[0].Trim();
                        string caption = imageParts.Length > 1 ? imageParts[1].Trim() : "";

                        // Добавляем изображение с подписью
                        AddImageBlock(container, imageName, caption);

                        // Добавляем оставшийся текст после изображения
                        if (!string.IsNullOrWhiteSpace(remainingText))
                        {
                            AddTextBlock(container, remainingText);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки теории: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Добавляет блок изображения с подписью в контейнер.
        /// </summary>
        /// <param name="container">Контейнер для добавления</param>
        /// <param name="imageName">Имя файла изображения</param>
        /// <param name="caption">Подпись под изображением</param>
        private void AddImageBlock(StackPanel container, string imageName, string caption = "")
        {
            if (string.IsNullOrWhiteSpace(imageName)) return;

            try
            {
                // Контейнер для изображения и подписи
                var imageContainer = new StackPanel
                {
                    Margin = new Thickness(0, 15, 0, 25),
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                // Создаем элемент Image с тенью
                Image img = new Image
                {
                    MaxHeight = 280,
                    Stretch = Stretch.Uniform,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                // Добавляем эффект тени для визуального выделения
                img.Effect = new DropShadowEffect
                {
                    Color = Colors.Black,
                    BlurRadius = 15,
                    ShadowDepth = 3,
                    Opacity = 0.18
                };

                // Пытаемся загрузить изображение из папки images
                string localPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", imageName);

                // Проверяем наличие в папке images (разный регистр)
                if (!System.IO.File.Exists(localPath))
                    localPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imageName);

                if (System.IO.File.Exists(localPath))
                {
                    // Загружаем из файловой системы
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(localPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    img.Source = bitmap;
                }
                else
                {
                    // Если файл не найден, пробуем загрузить из ресурсов приложения
                    try
                    {
                        string packUri = $"pack://application:,,,/images/{imageName}";
                        img.Source = new BitmapImage(new Uri(packUri, UriKind.Absolute));
                    }
                    catch
                    {
                        // Изображение не загружено - оставляем пустое место
                    }
                }

                imageContainer.Children.Add(img);

                // Добавляем подпись, если она указана
                if (!string.IsNullOrWhiteSpace(caption))
                {
                    var captionText = new TextBlock
                    {
                        Text = caption,
                        FontSize = 14,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555555")),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        TextAlignment = TextAlignment.Center,
                        Margin = new Thickness(0, 8, 0, 0),
                        FontStyle = FontStyles.Italic
                    };
                    imageContainer.Children.Add(captionText);
                }

                container.Children.Add(imageContainer);
            }
            catch (Exception ex)
            {
                // Логируем ошибку загрузки изображения в отладчик
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки изображения {imageName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Добавляет текстовый блок в контейнер.
        /// </summary>
        /// <param name="container">Контейнер для добавления</param>
        /// <param name="text">Текст для отображения</param>
        private void AddTextBlock(StackPanel container, string text)
        {
            TextBlock textBlock = new TextBlock
            {
                Text = text,
                FontSize = 16,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#02435A")),
                LineHeight = 24,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 5, 0, 15)
            };
            container.Children.Add(textBlock);
        }

        /// <summary>
        /// Настраивает кнопку возврата в заголовке главного окна.
        /// </summary>
        private void SetupBackButton()
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow == null) return;

            var backButton = new Button { Content = "← Назад" };
            backButton.Style = (Style)FindResource("BackButtonStyle");
            backButton.Click += (s, args) => MainWindow.FrameObject?.Navigate(new TheoryTopicsPage());
            mainWindow.Header_content.Content = backButton;
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки "Прочитал(а)".
        /// Скрывает кнопку чтения и показывает кнопку перехода к практике.
        /// </summary>
        /// <param name="sender">Кнопка "Прочитал(а)"</param>
        /// <param name="e">Параметры события</param>
        private void BtnRead_Click(object sender, RoutedEventArgs e)
        {
            BtnRead.Visibility = Visibility.Collapsed;
            BtnPractice.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки "Перейти к практике".
        /// Выполняет переход на страницу практических заданий.
        /// </summary>
        /// <param name="sender">Кнопка "Перейти к практике"</param>
        /// <param name="e">Параметры события</param>
        private void BtnPractice_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTheme != null && MainWindow.FrameObject != null)
            {
                MainWindow.FrameObject.Navigate(new PracticePage(_currentTheme.Id));
            }
        }
    }
}