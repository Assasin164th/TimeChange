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
using WPFJewery.classes;

namespace WPFJewery
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private string pwd = string.Empty;

        private void btnCapcha_Click(object sender, RoutedEventArgs e)
        {
            txtCap.Text = pwd = Helper.RandomString(6);
        }

        private void btnProver_Click(object sender, RoutedEventArgs e)
        {
            if (pwd == txtCap2.Text)
            {
                txtCap.Visibility = Visibility.Collapsed;
                txtCap2.Visibility = Visibility.Collapsed;
                btnCapcha.Visibility = Visibility.Collapsed;
                btnProver.Visibility = Visibility.Collapsed;
                btnLog.IsEnabled = true;
                txtLogin.IsEnabled = true;
                txtPass.IsEnabled = true;
            }
            else
            {
                MessageBox.Show("Не верно, попробуйте ещё раз", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnLog_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userObj = AppConnect.context.User.FirstOrDefault(
                    x => x.UserLogin == txtLogin.Text
                    && x.UserPassword == txtPass.Password);

                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет", "Ошибка авторизации",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                    
                    txtCap.Visibility = Visibility.Visible;
                    txtCap2.Visibility = Visibility.Visible;
                    btnCapcha.Visibility = Visibility.Visible;
                    btnProver.Visibility = Visibility.Visible;
                    txtLogin.Text = "";
                    txtPass.Password = "";
                    btnLog.IsEnabled = false;
                    txtLogin.IsEnabled = false;
                    txtPass.IsEnabled = false;
                }
                else
                {
                    switch (userObj.UserRole)
                    {
                        case 1:
                            Window1 window1 = new Window1();
                            window1.Show();
                            this.Close();
                            break;
                        case 2:
                            MessageBox.Show("Менеджер");
                            // окно менеджера
                            break;
                        case 3:
                            MessageBox.Show("Клиент");
                            // окно клиента
                            break;
                        default:
                            MessageBox.Show("Данные не обнаружены");
                            break;
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show("Ошибка " + Ex.Message.ToString() + "\nКритическая ошибка " +
                    "приложения", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
