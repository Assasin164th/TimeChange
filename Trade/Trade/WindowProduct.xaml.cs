using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace Trade
{

    public partial class Product
    {
        public string ManString
        {
            get { return "Производитель: " + Manufacturers.Name; }
        }

        public string CostString
        {
            get { return "Цена: " + ProductCost.ToString("0.##") + " руб."; }
        }

        public string UnitString
        {
            get { return ProductQuantityInStock.ToString() + " " + Units.Name.ToString(); }
        }

        public string NameString
        {
            get { return ProductArticleNumber.ToString() + " | " + ProductName; }
        }

        public string CategoryString
        {
            get { return "Категория: " + Categories.Name.ToString(); }
        }

        public string SuppliersString
        {
            get { return "Поставщик: " + Suppliers.Name.ToString(); }
        }

        public Boolean HasDiscount
        {
            get { return ProductDiscountAmount <= 0; }
        }

        public string CostTextDecoration
        {
            get { return HasDiscount ? "None" : "Strikethrough"; }
        }

        public string CostString2
        {
            get
            {
                double sale = ProductCost - (ProductCost / 100 * Convert.ToDouble(ProductDiscountAmount));
                if (!HasDiscount) return sale.ToString("#.##") + " рублей";
                else return " рублей";
            }
        }

        public string Sale
        {
            get
            {
                if (ProductDiscountAmount != 0) return "* скидка " + ProductDiscountAmount.ToString() + "%";
                else return "";
            }
        }
    }


    public partial class WindowProduct : Window, INotifyPropertyChanged
    {
        User currentUser = null;

        public WindowProduct(User user)
        {
            InitializeComponent();
            //productListView.ItemsSource = classes.AppConnect.context.Product.ToList();

            using (TradeEntities context = new TradeEntities())
            {
                if(user != null)
                {
                    currentUser = user;
                    statusUser.Text = $"{user.UserSurname} {user.UserName} {user.UserPatronymic} \r\t"; 
                    if(currentUser.UserRole == 1 && currentUser != null) 
                        _IsAdmMode = true ;
                } 
            }

            this.DataContext = this;
            ProductList = classes.AppConnect.context.Product.ToList();
            FilterManufacturers.Add(new Manufacturers() { Name = "Все производители" });
            FilterManufacturers.AddRange(classes.AppConnect.context.Manufacturers.ToList());
        }

        public Boolean _IsAdmMode = false;
        public Boolean IsAdmMode
        {
            get { return _IsAdmMode; }
            set
            {
                _IsAdmMode = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("AdminVisibility"));
                }
            }
        }
        public string AdminVisibility
        {
            get
            {
                if (IsAdmMode) return "Visible";
                return "Collapsed";
            }
        }

        public int ProductCount
        {
            get
            {
                return _ProductList.Count;
            }
        }
        public int FilteredProductCount
        {
            get
            {
                return ProductList.Count;
            }
        }

        private List<Product> _ProductList;
        public List<Product> ProductList
        {
            get
            {
                var FilteredProductList = _ProductList.FindAll(item => item.Manufacturers.Name == CurrentFilter.Item1);

                if (FilteredProductList.Count > 0)
                {
                    if (SearchFilter != "")
                    {
                        FilteredProductList = FilteredProductList.Where(item =>
                            item.ProductName.IndexOf(SearchFilter, StringComparison.OrdinalIgnoreCase) != -1 ||
                            item.ProductDescription.IndexOf(SearchFilter, StringComparison.OrdinalIgnoreCase) != -1).ToList();
                    }
                    if (SortPriceAscending)
                        return FilteredProductList.OrderBy(item => item.ProductCost).ToList();
                    else
                        return FilteredProductList.OrderByDescending(item => item.ProductCost).ToList();
                }
                else
                {
                    if (SearchFilter != "")
                    {
                        FilteredProductList = _ProductList.ToList();
                        FilteredProductList = FilteredProductList.Where(item =>
                            item.ProductName.IndexOf(SearchFilter, StringComparison.OrdinalIgnoreCase) != -1 ||
                            item.ProductDescription.IndexOf(SearchFilter, StringComparison.OrdinalIgnoreCase) != -1).ToList();
                        return FilteredProductList;
                    }
                    if (SortPriceAscending)
                        return _ProductList.OrderBy(item => item.ProductCost).ToList();
                    else
                        return _ProductList.OrderByDescending(item => item.ProductCost).ToList();
                }
            }
            set
            {
                _ProductList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductList"));
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductCount"));
                    PropertyChanged(this, new PropertyChangedEventArgs("FilteredProductCount"));
                }
            }
        }

        private List<Manufacturers> FilterManufacturers = new List<Manufacturers>();
        public List<string> FilterNameList
        {
            get
            {
                return FilterManufacturers.Select(item => item.Name).ToList();
            }
        }

        private Tuple<string> _CurrentFilter = Tuple.Create(string.Concat());
        public Tuple<string> CurrentFilter
        {
            get
            {
                return _CurrentFilter;
            }
            set
            {
                _CurrentFilter = value;
                if(PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductList"));
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductCount"));
                    PropertyChanged(this, new PropertyChangedEventArgs("FilteredProductCount"));
                }
            }
        }

        private Boolean _SortPriceAscending = true;
        public event PropertyChangedEventHandler PropertyChanged;
        public Boolean SortPriceAscending
        {
            get { return _SortPriceAscending; }
            set
            {
                _SortPriceAscending = value;
                if(PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductList"));
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductCount"));
                    PropertyChanged(this, new PropertyChangedEventArgs("FilteredProductCount"));
                }
            }
        }

        private string _SearchFilter = "";
        public string SearchFilter
        {
            get
            {
                return _SearchFilter;
            }
            set
            {
                _SearchFilter = value;
                if(PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductList"));
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductCount"));
                    PropertyChanged(this, new PropertyChangedEventArgs("FilteredProductCount"));
                }
            }
        }

        private void exitButton_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        private void sortUserComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void fiterUserComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CurrentFilter = Tuple.Create(FilterNameList[filterUserComboBox.SelectedIndex]);
        }

        private void sortUserComboBox_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }

        private void clearButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void exitBtn_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        private void productListview_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            SortPriceAscending = (sender as RadioButton).Tag.ToString() == "1";
        }

        private void searchBox_KeyUp(object sender, KeyEventArgs e)
        {
            SearchFilter = searchBox.Text;
        }

        private void btnRed_Click(object sender, RoutedEventArgs e)
        {
            var SelectedProduct = productListView.SelectedItem as Product;
            var EditProductWindow = new ProductWindow(SelectedProduct);
            if((bool)EditProductWindow.ShowDialog())
            {
                PropertyChanged(this, new PropertyChangedEventArgs("ProductList"));
                PropertyChanged(this, new PropertyChangedEventArgs("ProductCount"));
                PropertyChanged(this, new PropertyChangedEventArgs("FilteredProductCount"));
            }
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            var item = productListView.SelectedItem as Product;
            if (item.OrderProduct.Count > 0)
            {
                MessageBox.Show("Нельзя удалять продукцию");
                return;
            }
            classes.AppConnect.context.Product.Remove(item);
            classes.AppConnect.context.SaveChanges();
            ProductList = classes.AppConnect.context.Product.ToList();
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            var NewProduct = new Product();
            var NewProductWindow = new ProductWindow(NewProduct);
            if((bool)NewProductWindow.ShowDialog())
            {
                ProductList = classes.AppConnect.context.Product.ToList();
                PropertyChanged(this, new PropertyChangedEventArgs("ProductList"));
                PropertyChanged(this, new PropertyChangedEventArgs("ProductCount"));
                PropertyChanged(this, new PropertyChangedEventArgs("FilteredProductCount"));
            }
        }
    }
}
