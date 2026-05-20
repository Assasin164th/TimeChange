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
    /// Логика взаимодействия для PageProduct.xaml
    /// </summary>
    public partial class PageProduct : Page
    {
        public PageProduct()
        {
            InitializeComponent();
            this.DataContext = this;
            listProduct.ItemsSource = AppConnect.context.Product.ToList();

            var products = AppConnect.context.Product.ToList();
            if (products.Any())
            {
                listProduct.ItemsSource = products;
            }
            else
            {
                MessageBox.Show("Нет данных для отображения");
            }
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void cmbFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void txtPoisk_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
