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

namespace Vosmerka.WindowsApp
{
    /// <summary>
    /// Логика взаимодействия для enterCostWindow.xaml
    /// </summary>
    public partial class enterCostWindow : Window
    {
        public enterCostWindow(decimal AvgCost)
        {
            InitializeComponent();
            CostTextBox.Text = AvgCost.ToString();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {

        }

        // Обновляем публичную переменную с которой будем считывать результат
        public decimal Result;
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Пробуем сконвертировать число
                Result = Convert.ToDecimal(CostTextBox.Text);
                // При присвоении результата свойству DialogResult окно закрывается
                DialogResult = true;
            }
            catch (Exception)
            {
                MessageBox.Show("Стоимость должна быть числом!");
            }
        }
    }
}
