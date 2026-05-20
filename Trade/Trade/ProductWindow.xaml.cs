using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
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
    public partial class ProductWindow : Window, INotifyPropertyChanged
    {
        public Product CurrentProduct { get; set; }

        public string WindowName
        {
            get { return CurrentProduct.ProductArticleNumber == null ? "Новый продукт" : "Редактирование продукта"; }
        }

        public IEnumerable<Categories> CategoriesList { get; set; }
        public IEnumerable<Manufacturers> ManufacturersList { get; set; }
        public IEnumerable<Units> UnitsList { get; set; }
        public IEnumerable<Suppliers> SuppliersList { get; set; }

        public ProductWindow(Product product)
        {
            CurrentProduct = product;
            InitializeComponent();
            DataContext = this;

            using(var context = new TradeEntities())
            {
                CategoriesList = classes.AppConnect.context.Categories.ToList();
                ManufacturersList = classes.AppConnect.context.Manufacturers.ToList();
                UnitsList = classes.AppConnect.context.Units.ToList();
                SuppliersList = classes.AppConnect.context.Suppliers.ToList();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void GetImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog GetImageDialog = new OpenFileDialog();
            GetImageDialog.Filter = "Файлы изображений: (*.png, *jpg|*.png;*.jpg)";
            GetImageDialog.InitialDirectory = Environment.CurrentDirectory;
            if (GetImageDialog.ShowDialog() == true )
            {
                CurrentProduct.ProductPhoto = GetImageDialog.FileName.Substring(Environment.CurrentDirectory.Length + 1);
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("CurrentProduct"));
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Product product = classes.AppConnect.context.Product.Find(CurrentProduct.ProductArticleNumber);
            if (product == null)
                classes.AppConnect.context.Product.Add(CurrentProduct);
            try
            {
                classes.AppConnect.context.SaveChanges();
            }
            catch { }
            DialogResult = true;
        }
    }
}
