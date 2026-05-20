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
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (NamMain.Text != "") Result.Text = Convert.ToString(Convert.ToInt32(NamMain.Text), 2);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (NamMain.Text != "") Result.Text = Convert.ToString(Convert.ToInt32(NamMain.Text), 8);
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

            if (NamMain.Text != "") Result.Text = Convert.ToString(Convert.ToInt32(NamMain.Text), 16);
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Result.Text = "";
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            if (NamMain.Text != "")
            {
                int a = 1;
                for (int i = 1; i <= Convert.ToDouble(NamMain.Text); i++)
                {
                    a *= i;
                }
                Result.Text = Convert.ToString(a);

            }
        }

        private void Cos_Click(object sender, RoutedEventArgs e)
        {
            if (NamMain.Text != "") Result.Text = Convert.ToString(Math.Cos(Convert.ToDouble(NamMain.Text)));
        }

        private void Sin_Click(object sender, RoutedEventArgs e)
        {
            if (NamMain.Text != "") Result.Text = Convert.ToString(Math.Sin(Convert.ToDouble(NamMain.Text)));

        }

        private void Tg_Click(object sender, RoutedEventArgs e)
        {
            if (NamMain.Text != "") Result.Text = Convert.ToString(Math.Tan(Convert.ToDouble(NamMain.Text)));
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            if (NamMain.Text != "") Result.Text = Convert.ToString(Math.Round(Math.Sqrt(Convert.ToDouble(NamMain.Text)), 2));
        }

        private void NamMain_TextChanged(object sender, TextChangedEventArgs e)
        {
        }
    }
}
