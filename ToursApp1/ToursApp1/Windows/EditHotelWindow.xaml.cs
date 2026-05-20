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
    /// Логика взаимодействия для EditHotelWindow.xaml
    /// </summary>
    public partial class EditHotelWindow : Window
    {
        private ToursEntities context;
        private Hotel hotel;
        private HotelWindow _window;

        public EditHotelWindow(ToursEntities _context, object o, HotelWindow hotelWindow)
        {
            InitializeComponent();

            hotel = (o as Button).DataContext as Hotel;
            context = _context;
            _window = hotelWindow;

            TxtName.Text = hotel.Name;
            TxtCountOfStars.Text = Convert.ToString(hotel.CountOfStars);
            TxtDescription.Text = hotel.Description;

            CmbCountry.ItemsSource = context.Country.ToList();
        }

        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(hotel.Name, "Хотите удалить отель?", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                context.Hotel.Remove(hotel);
                context.SaveChanges();
                _window.RefreshHotels();
                this.Close();
            }
        }

        private void BtnUpd_Click(object sender, RoutedEventArgs e)
        {
            hotel.Name = TxtName.Text;
            hotel.CountOfStars = Convert.ToInt32(TxtCountOfStars.Text);
            hotel.Description = TxtDescription.Text;
            hotel.Country = CmbCountry.SelectedItem as Country;
            _window.RefreshHotels();
            context.SaveChanges();
            this.Close();
        }
    }
}
