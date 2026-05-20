using Microsoft.Win32;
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
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.ComponentModel;

namespace Vosmerka.WindowsApp
{
    /// <summary>
    /// Логика взаимодействия для EditProductWindow.xaml
    /// </summary>
    public partial class EditProductWindow : Window, INotifyPropertyChanged
    {
        public Product CurrentProduct { get; set; }

        public string WindowName
        {
            get
            {
                return CurrentProduct.ID == 0 ? "Новый продукт" : "Редактирование продукции";
            }
        }

        public IEnumerable<ProductType> ProductTypeList { get; set; }

        public EditProductWindow(Product EditProduct)
        {
            InitializeComponent();
            DataContext = this;
            CurrentProduct = EditProduct;

            using (var context = new VosmerkaEntities1())
            {
                ProductTypeList = context.ProductType.ToList();
            }
        }

        private void Invalidate(string ComponentName = "ProductList")
        {
            if (PropertyChanged != null)
                PropertyChanged(
                    this,
                    new PropertyChangedEventArgs(ComponentName));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void ChangeName_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            // Задаём филтр для выбираемых файлов
            // До символа | идёт произвольный текст, после - шаблоны
            // Файлов, разделённые точкой с запятой
            dlg.Filter = "Файлы изображений (*.png, *.jpg)|*.png;*.jpg";
            // Чтобы не искать по всему диску можем задать начальный каталог
            dlg.InitialDirectory = Environment.CurrentDirectory;
            if(dlg.ShowDialog() == true)
            {
                // Перед присвоением пути к картинке обрезаем начало строкаи
                // Т.к. диалог возвращает полный путь
                CurrentProduct.Image = dlg.FileName.Substring(Environment.CurrentDirectory.Length+1);
                Invalidate();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new VosmerkaEntities1())
            {
                // Вся работа с БД должна быть завёрнута в исключения
                try
                {
                    Product product = null;
                    if (CurrentProduct.ID != 0)
                        product = context.Product.Find(CurrentProduct.ID);
                    else
                        product = new Product();

                    if (product != null)
                    {
                        // Добавляем проверки
                        product.Title = CurrentProduct.Title;
                        product.ArticleNumber = CurrentProduct.ArticleNumber;
                        product.ProductTypeID = CurrentProduct.ProductTypeID;
                        product.MinCostForAgent = CurrentProduct.MinCostForAgent;
                        product.ProductionPersonCount = CurrentProduct.ProductionPersonCount;
                        product.ProductionWorkshopNumber = CurrentProduct.ProductionWorkshopNumber;
                        product.Description = CurrentProduct.Description;
                        product.Image = CurrentProduct.Image;
                        if (product.ID == 0)
                            context.Product.Add(product);
                        else
                            context.Product.AddOrUpdate(product);

                        if (context.SaveChanges() > 0)
                        {
                            DialogResult = true;
                        }
                    
                    }
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null)
                        MessageBox.Show(ex.InnerException.Message);
                    else MessageBox.Show(ex.Message);
                }
            }
        }

        private void del_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new VosmerkaEntities1())
            {
                try
                {
                    var saleCount = context.ProductSale.Where(ps => ps.ProductID == CurrentProduct.ID).Count();
                    if (saleCount > 0)
                        throw new Exception("Нельзя удалить продукт с продажами");
                    var product = context.Product.Find(CurrentProduct.ID);
                    context.Product.Remove(product);
                    if (context.SaveChanges() > 0)
                    {
                        DialogResult = true;
                    }
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null)
                        MessageBox.Show(ex.InnerException.Message);
                    else 
                        MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
