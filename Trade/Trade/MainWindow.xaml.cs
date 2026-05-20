using EasyCaptcha.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Trade
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string captcha;
        public bool showCaptcha;
        public int verifyCheck = 0;

        public MainWindow()
        {
            InitializeComponent();
            showCaptcha = false;
            generateCaptcha();
        }

        private void generateCaptcha()
        {
            LoginCaptcha.CreateCaptcha(Captcha.LetterOption.Alphanumeric, 4);
            captcha = LoginCaptcha.CaptchaText;
            captchaInputValue.Text = "";
        }

        async void disableButton()
        {
            loginBtn.IsEnabled = false;
            await Task.Delay(TimeSpan.FromSeconds(10));
            loginBtn.IsEnabled = true;
        }

        private void loginBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(showCaptcha == true && captchaInputValue.Text != captcha)
                {
                    MessageBox.Show("Введите капчу корректно");
                    verifyCheck++;
                    if (verifyCheck > 0)
                    {
                        disableButton();
                        generateCaptcha();
                    }
                    return;
                }
                var user = classes.AppConnect.context.User.Where(p => p.UserLogin == loginInput.Text &&
                    p.UserPassword == passwordInput.Password).FirstOrDefault();
                if (user != null)
                {
                    switch(user.UserRole)
                    {
                        case 1:
                            new WindowProduct(user).Show();
                            this.Close();
                            break;
                        case 2:
                            new WindowProduct(user).Show();
                            this.Close();
                            break;
                        case 3:
                            new WindowProduct(user).Show();
                            this.Close();
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль. Попробуйте ещё раз!");
                    generateCaptcha();
                    captchaInput.Visibility = Visibility.Visible;
                    LoginCaptcha.Visibility = Visibility.Visible;
                    showCaptcha = true;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка. Попробуйте снова позже");
            }
        }

        private void guestBtn_Click(object sender, RoutedEventArgs e)
        {
            new WindowProduct(null).Show();
            this.Close();
        }
    }
}
