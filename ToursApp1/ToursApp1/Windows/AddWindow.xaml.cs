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

namespace ToursApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddWindow.xaml
    /// </summary>
    public partial class AddWindow : Window
    {
        private ToursEntities context;
        private HotelWindow window;

        public AddWindow(ToursEntities context, HotelWindow window)
        {
            InitializeComponent();
            this.context = context;
            this.window = window;
            CmbCountry.ItemsSource = context.Country.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            context.Hotel.Add(new Hotel()
            {
                Name = TxtName.Text,
                CountOfStars = Convert.ToInt32(TxtCountOfStars.Text),
                Description = TxtDescription.Text,
                Country = CmbCountry.SelectedItem as Country
            });
            context.SaveChanges();
            window.RefreshHotels();
            this.Close();
        }
    }
}
