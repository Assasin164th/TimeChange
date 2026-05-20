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

namespace WPFAuth.PageMain
{
    /// <summary>
    /// Логика взаимодействия для PageLogin.xaml
    /// </summary>
    public partial class PageLogin : Page
        {
            public PageLogin()
            {
                InitializeComponent();
            }

            private void btnAuth_Click(object sender, RoutedEventArgs e)
            {
                try
                {


                    var userObj = classes.AppConnect.context.User1.FirstOrDefault(x => x.Login == txtLogin.Text && x.Password == txtPass.Password);
                    if (userObj == null)
                    {
                        MessageBox.Show("Такого пользователя нет!", "Ошибка авторизации!", MessageBoxButton.OK, MessageBoxImage.Error);

                    }
                    else
                    {
                        switch (userObj.idRole)
                        {
                            case 1:
                                MessageBox.Show("Здравствуйте, администратор " + userObj.Name, "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                                break;
                            case 2:
                                MessageBox.Show("Здравствуйте, студент " + userObj.Name, "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                                break;
                            case 3:
                                MessageBox.Show("Здравствуйте, преподаватель " + userObj.Name, "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
                                break;
                            default:
                                MessageBox.Show("Данные не обнаружены", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
                                break;
                        }
                    }
                }
                catch (Exception Ex)
                {
                    MessageBox.Show("Ошибка " + Ex.Message.ToString() + "Критическая работа приложения", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }

        private void btnReg_Click(object sender, RoutedEventArgs e)
        {
            classes.AppFrame.frMain.Navigate(new PageCreateAcc());
        }
    }
}
