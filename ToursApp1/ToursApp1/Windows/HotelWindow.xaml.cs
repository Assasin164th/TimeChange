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
    /// Логика взаимодействия для HotelWindow.xaml
    /// </summary>
    public partial class HotelWindow : Window
    {
        public static ToursEntities _context = new ToursEntities();
        private Hotel _hotel;
        private int _currentPage = 1;
        private int _maxPage = 0;
        public HotelWindow()
        {
            InitializeComponent();
            RefreshHotels();
            // DataGridHotels.ItemsSource = _context.Hotel.ToList();
        }

        public void RefreshHotels()
        {
            DataGridHotels.ItemsSource = _context.Hotel.OrderBy(h => h.Name).ToList();
            _maxPage = Convert.ToInt32(Math.Ceiling(_context.Hotel.ToList().Count * 1.0 / 10));
            var listHotels = _context.Hotel.ToList().Skip(
                (_currentPage - 1) * 10).Take(10).ToList();
            LbtTotalPages.Content = "of " + _maxPage.ToString();
            TxtCurrentPageNumber.Text = _currentPage.ToString();
            DataGridHotels.ItemsSource = listHotels;
        }




        private void BtnEditHotel_Click(object sender, RoutedEventArgs e)
        {
            Windows.EditHotelWindow editHotelWindow = new EditHotelWindow(_context, sender, this);
            editHotelWindow.ShowDialog();
        }

        private void GoFirstBtn_Click(object sender, RoutedEventArgs e)
        {
            _currentPage = 1;
            RefreshHotels();
        }

        private void GoPrevBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage - 1 < 1)
            {
                return;
            }
            _currentPage = _currentPage - 1;
            RefreshHotels();
        }

        private void TxtCurrentPageNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_currentPage > 0 && _currentPage < _maxPage
                && TxtCurrentPageNumber.Text != "")
            {
                return;
            }
            _currentPage = Convert.ToInt32(TxtCurrentPageNumber.Text);
            RefreshHotels();
        }

        private void GoNextBTN_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage + 1 > _maxPage)
            {
                return;
            }
            _currentPage = _currentPage + 1;
            RefreshHotels();
        }

        private void GoLastBTN_Click(object sender, RoutedEventArgs e)
        {
            _currentPage = _maxPage;
            RefreshHotels();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Windows.AddWindow addWindow = new AddWindow(_context, this);
            addWindow.Show();
        }
    }
}
