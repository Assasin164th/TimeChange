using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Policy;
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
using System.Data.Entity;

namespace Vosmerka
{
    public partial class Product
    {
        public Uri ImgUri
        {
            get
            {
                return new Uri(System.IO.Path.Combine(Environment.CurrentDirectory, Image ?? ""));
            }
        }
    
        private string _materialString = null;
        private double _materialSum = 0;

        public string MaterialString
        {
            get
            {
                if (_materialString == null)
                {
                    using (var context = new VosmerkaEntities1())
                    {
                        _materialString = "";
                        // Перебираем массив материалов продуктов
                        foreach (var item in ProductMaterial)
                        {
                            // Ищем его по айди
                            var material = context.Material.Where(m => m.ID == item.MaterialID).First();
                            // Формируем строку 
                            _materialString += material?.Title + ", ";
                            // Формируем цену, учитывая кол-во материалов
                            _materialSum += Convert.ToDouble(material?.Cost ?? 0) * (item.Count ?? 0);
                        }
                    }
                }
                return _materialString;
            }
        }

        public double MaterialSum
        {
            get
            {
                return _materialSum;
            }
        }

        public string BackColor
        {
            get
            {
                if (ProductSale.Count == 0)
                    return "#faa";
                var LastScale = ProductSale.Max(ps => ps.SaleDate);
                var TimeData = DateTime.Now - LastScale;
                if (TimeData.TotalDays > 30)
                    return "#faa";
                return "#faa";
            }
        }
    }

    public partial class MainWindow : Window
    {
        private int _page = 1;
        private int _maxPage = 0;
        private string _FindName;
        private List<Product> products = new List<Product>();
        // Список для фильтрации
        public List<ProductType> TypeList { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Refresh();
            this.DataContext = this;
            TypeList = classes.Core._context.ProductType.ToList();
            TypeList.Insert(0, new ProductType { Title = "Все типы продукции" });
        }

        public void Refresh()
        {
            ProductLV.ItemsSource = classes.Core._context.Product.ToList();
            _maxPage = Convert.ToInt32(Math.Ceiling(classes.Core._context.Product.ToList().Count * 1.0 / 20));
            var listProduct = classes.Core._context.Product.ToList().Skip(_page * 20).Take(20).ToList();
            txtPage.Text = _page.ToString();
            ProductLV.ItemsSource = listProduct;
        }

        private IEnumerable<Product> products2 { get; set; }
        private void FindName_SelectionChanged(object sender, RoutedEventArgs e)
        {
            products2 = classes.Core._context.Product.ToList();
            _FindName = findName.Text;
            if (findName.Text != "")
            {
                products2 = products2.Where(
                    p => p.Title.IndexOf(_FindName, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.Description.IndexOf(_FindName, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            else
            {
                products2 = classes.Core._context.Product.ToList();
            }
            ProductLV.ItemsSource = products2;
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void PrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (_page - 1 < 1)
            { return; }
            _page = _page - 1;
            Refresh();
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            if (_page + 1 >= _maxPage)
            { return; }
            _page = _page + 1;
            Refresh();
        }

        public string[] SortList { get; set; } =
        {
            "Без сортировки",
            "название по убыванию",
            "название по возрастанию",
            "номер цеха по убыванию",
            "номер цеха по возрастанию",
            "цена по убыванию",
            "цена по возрастанию"
        };

        private int SortType = 0;
        private void SortCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            products = classes.Core._context.Product.ToList();
            SortType = SortCmb.SelectedIndex;
            switch(SortType)
            {
                case 1:
                    products = products.OrderByDescending(p => p.Title)
                        .ToList(); break;
                case 2:
                    products = products.OrderBy(p => p.Title)
                        .ToList(); break;
                case 3:
                    products = products.OrderByDescending (p => p.ProductionWorkshopNumber)
                        .ToList(); break;
                case 4:
                    products = products.OrderBy (p => p.ProductionWorkshopNumber)
                        .ToList(); break;
                case 5:
                    products = products.OrderByDescending(p => p.MaterialSum)
                        .ToList(); break;
            }
            ProductLV.ItemsSource = products.Skip(20 * _page).Take(20);
        }

        private int typeFiltr = 0;
        private void FiltrCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            products2 = classes.Core._context.Product.ToList();
            typeFiltr = (FiltrCmb.SelectedItem as ProductType).ID;
            if (typeFiltr > 0)
                products2 = products2.Where(p => p.ProductTypeID == typeFiltr);
            ProductLV.ItemsSource = products2;
        }

        private void CostBTN_Click(object sender, RoutedEventArgs e)
        {
            decimal sum = 0;
            List<int> idList = new List<int>();
            foreach (Product item in ProductLV.SelectedItems)
            {
                sum += item.MinCostForAgent;
                idList.Add(item.ID);
            }
            // Создаём окно, передавая ему среднюю цену
            var NewWindow = new WindowsApp.enterCostWindow(
                sum / ProductLV.SelectedItems.Count);
            // Показываем модальное окно
            NewWindow.ShowDialog();

            if((bool)NewWindow.DialogResult)
            {
                using (var context = new VosmerkaEntities1())
                {
                    //Выделяем выбранные продукты из БД
                    var query = context.Product.Where(p => idList.Contains(p.ID));
                    // Меняем стоимость
                    foreach (var prod in query)
                    {
                        prod.MinCostForAgent = NewWindow.Result;
                    }
                    // Сохраняем данные
                    context.SaveChanges();
                    // Перечитываем список продукции
                    var r = context.Product
                        .Include(p => p.ProductType)
                        .Include(p => p.ProductMaterial)
                        .ToList();
                    ProductLV.ItemsSource = r.ToList();
                }
            }
        }

        private void ProductLV_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // В создаваемое окно передаём выбранный продукт
            var NewEditWindow = new WindowsApp.EditProductWindow(ProductLV.SelectedItem as Product);
            if((bool)NewEditWindow.ShowDialog())
            {
                // При успешном сохранении продукта перечитываем список продукции
                using(var context = new VosmerkaEntities1())
                {
                    var r = context.Product
                        .Include(p => p.ProductType)
                        .Include(p => p.ProductMaterial)
                        .ToList();
                    ProductLV.ItemsSource = r.Skip(20 * _page).Take(20);
                }
            }
        }

        private void newProd_Click(object sender, RoutedEventArgs e)
        {
            var NewEditWindow = new WindowsApp.EditProductWindow(new Product());
            if((bool)NewEditWindow.ShowDialog())
            {
                using (var context = new VosmerkaEntities1())
                {
                    var r = context.Product
                        .Include(p => p.ProductType)
                        .Include(p => p.ProductMaterial)
                        .ToList();
                    ProductLV.ItemsSource = r.ToList();
                }
            }
        }

        private void Materials_Click(object sender, RoutedEventArgs e)
        {
            var Materials = new WindowsApp.MaterialWindow();
            Materials.Show();
        }
    }
}
