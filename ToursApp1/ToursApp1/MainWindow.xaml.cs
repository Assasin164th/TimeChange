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

namespace ToursApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ToursEntities _context = new ToursEntities();

        private List<Tour> _tours = new List<Tour>();
        private string SelectedType;
        private string FindedName;

        public MainWindow()
        {
            InitializeComponent();
            ListTours.ItemsSource = _context.Tour.OrderBy(tour => tour.Name).ToList();

            List<Type> types = new List<Type>();
            types.Add(new Type() { Name = "Все типы" });
            types.AddRange(_context.Type.OrderBy(t => t.Name).ToList());

            CmbType.ItemsSource = types;
        }

        private void TxtFindTourName_TextChanged(object sender, TextChangedEventArgs e)
        {
            FindedName = TxtFindTourName.Text;
            _tours = _context.Tour.OrderBy(tour => tour.Name).ToList();
            if (TxtFindTourName.Text != "")
            {
                _tours = _tours.OrderBy(t => t.Name).Where(t => t.Name.ToLower().Contains(FindedName)).ToList();
            }
            else
            {
                _tours = _context.Tour.ToList();
            }
            ListTours.ItemsSource = _tours;
        }

        private void ChbActual_Unchecked(object sender, RoutedEventArgs e)
        {
            _tours = _context.Tour.OrderBy(tour => tour.Name).ToList();
            ListTours.ItemsSource = _tours;
        }

        private void ChbActual_Checked(object sender, RoutedEventArgs e)
        {
            _tours = _context.Tour.OrderBy(tour => tour.Name).ToList();
            if ((bool)ChbActual.IsChecked)
            {
                _tours = _tours.OrderBy(t => t.Name).Where(t => t.IsActual == true).ToList();
            }
            ListTours.ItemsSource = _tours;
        }

        private void CmbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _tours = _context.Tour.OrderBy(tour => tour.Name).ToList();
            Type type = CmbType.SelectedItem as Type;
            SelectedType = type.Name;
            _tours = (from t in _tours from tn in t.Type where tn.Name == SelectedType select t).ToList();
            if (SelectedType == "Все типы")
            {
                _tours = _context.Tour.OrderBy(tour => tour.Name).ToList();
            }
            ListTours.ItemsSource = _tours;
        }

        private void BtnShowHotelWindow_Click(object sender, RoutedEventArgs e)
        {
            Windows.HotelWindow window = new Windows.HotelWindow();
            window.ShowDialog();
        }

        private void BtnShowComments_Click(object sender, RoutedEventArgs e)
        {
            Windows.CommentsWindow window = new Windows.CommentsWindow();
            window.ShowDialog();
        }
    }
}
