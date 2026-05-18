using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace CoffeeCantata.Pages
{
    public partial class AuthorizationPage : Page
    {
        Models.УП_01Entities db = new Models.УП_01Entities();

        private int _failedAttempts = 0;
        private string _currentCaptchaText = "";
        private DispatcherTimer _blockTimer;
        private DateTime _blockEndTime;

        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private Bitmap GenerateCaptchaImage(string text)
        {
            Bitmap bitmap = new Bitmap(250, 80);
            Random rand = new Random();

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);

                for (int i = 0; i < text.Length; i++)
                {
                    using (Font font = new Font("Arial", 28, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))
                    {
                        float yOffset = rand.Next(10, 45);
                        PointF point = new PointF(30 + i * 45, yOffset);
                        g.DrawString(text[i].ToString(), font, Brushes.Black, point);
                    }
                }

                for (int i = 0; i < 25; i++)
                {
                    g.DrawLine(new Pen(Color.Gray, 1),
                        rand.Next(0, 250), rand.Next(0, 80),
                        rand.Next(0, 250), rand.Next(0, 80));
                }

                for (int i = 0; i < 300; i++)
                {
                    bitmap.SetPixel(rand.Next(0, 250), rand.Next(0, 80), Color.Gray);
                }
            }

            return bitmap;
        }

        private BitmapImage ConvertBitmapToBitmapImage(Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, ImageFormat.Png);
                memory.Position = 0;
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                return bitmapImage;
            }
        }

        private void RefreshCaptcha()
        {
            _currentCaptchaText = GenerateRandomString(4);
            Bitmap captchaBitmap = GenerateCaptchaImage(_currentCaptchaText);
            captchaImage.Source = ConvertBitmapToBitmapImage(captchaBitmap);
            captchaTextBox.Text = "";
        }

        private void StartBlocking()
        {
            try
            {
                // Блокируем кнопку
                enterButton.IsEnabled = false;
                _blockEndTime = DateTime.Now.AddSeconds(10);

                // Показываем текст блокировки
                if (timerTextBlock != null)
                {
                    timerTextBlock.Text = "Доступ заблокирован. Подождите 10 секунд...";
                    timerTextBlock.Visibility = Visibility.Visible;
                }

                // Запускаем таймер
                _blockTimer = new DispatcherTimer();
                _blockTimer.Interval = TimeSpan.FromSeconds(1);
                _blockTimer.Tick += TimerTick;
                _blockTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка блокировки: " + ex.Message);
            }
        }

        private void TimerTick(object sender, EventArgs e)
        {
            try
            {
                TimeSpan remaining = _blockEndTime - DateTime.Now;

                if (remaining.TotalSeconds <= 0)
                {
                    // Снимаем блокировку
                    _blockTimer.Stop();
                    enterButton.IsEnabled = true;

                    if (timerTextBlock != null)
                    {
                        timerTextBlock.Text = "";
                        timerTextBlock.Visibility = Visibility.Collapsed;
                    }

                    _failedAttempts = 0;
                    captchaPanel.Visibility = Visibility.Collapsed;
                }
                else
                {
                    // Обновляем таймер
                    if (timerTextBlock != null)
                    {
                        timerTextBlock.Text = $"Доступ заблокирован. Подождите {remaining.Seconds} секунд...";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка таймера: " + ex.Message);
            }
        }

        private void enterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка блокировки
                if (_blockEndTime > DateTime.Now)
                {
                    MessageBox.Show($"Доступ заблокирован. Подождите {(_blockEndTime - DateTime.Now).Seconds} секунд.",
                        "Блокировка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string login = loginBox.Text.Trim();
                string password = passwordBox.Password;

                // ========== ИСПРАВЛЕННАЯ ЛОГИКА ==========

                // Если CAPTCHA уже показана - проверяем её
                if (_failedAttempts >= 1 && captchaPanel.Visibility == Visibility.Visible)
                {
                    if (captchaTextBox.Text != _currentCaptchaText)
                    {
                        MessageBox.Show("Неверный код с картинки.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        RefreshCaptcha();

                        // Увеличиваем счетчик неудачных попыток и проверяем блокировку
                        _failedAttempts++;
                        if (_failedAttempts >= 2)
                        {
                            StartBlocking();
                        }
                        return;
                    }
                }

                // Поиск пользователя
                var userObj = db.Users.FirstOrDefault(x => x.Email == login && x.Passwrd == password);

                if (userObj != null)
                {
                    // Успешный вход
                    _failedAttempts = 0;
                    captchaPanel.Visibility = Visibility.Collapsed;
                    if (timerTextBlock != null) timerTextBlock.Visibility = Visibility.Collapsed;

                    string fullName = $"{userObj.LasrtName} {userObj.FirstName} {userObj.Middlename}".Trim();

                    switch (userObj.IDEmployeeRole)
                    {
                        case 1:
                            NavigationService.Navigate(new ClientPage(fullName));
                            break;
                        case 2:
                            NavigationService.Navigate(new ManagerPage(fullName));
                            break;
                        case 3:
                            NavigationService.Navigate(new AdministratorPage(fullName));
                            break;
                        default:
                            NavigationService.Navigate(new GuestPage());
                            break;
                    }
                }
                else
                {
                    
                    _failedAttempts++;
                    MessageBox.Show("Неверный логин или пароль.", "Уведомление",
                        MessageBoxButton.OK, MessageBoxImage.Warning);

                    
                    if (_failedAttempts >= 1)
                    {
                        captchaPanel.Visibility = Visibility.Visible;
                        RefreshCaptcha();
                    }

                    
                    if (_failedAttempts >= 2)
                    {
                        StartBlocking();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void guestLink_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GuestPage());
        }
    }
}