using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Migrations;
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
using Vosmerka;

namespace Vosmerka.WindowsApp
{
    /// <summary>
    /// Логика взаимодействия для EditMaterialsWindow.xaml
    /// </summary>
    public partial class EditMaterial : Window, INotifyPropertyChanged
    {
        public Material CurrentMaterial { get; set; }
        public string WindowName
        {
            get
            {
                return CurrentMaterial.ID == 0 ? "Новый материал" : "Редактирование материала";
            }
        }
        public IEnumerable<MaterialType> MaterialTypeList { get; set; }
        public EditMaterial(Material EditMaterial)
        {
            InitializeComponent();
            DataContext = this;
            CurrentMaterial = EditMaterial;
            using (var context = new VosmerkaEntities1())
            {
                MaterialTypeList = context.MaterialType.ToList();
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        private void Invalidate(string ComponentName = "MaterialList")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(ComponentName));
            }
        }
        private void ChangeName_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Файлы изображений: (*.png, *.jpg)|*.png;*.jpg";
            dlg.InitialDirectory = Environment.CurrentDirectory;
            if (dlg.ShowDialog() == true)
            {
                CurrentMaterial.Image = dlg.FileName.Substring(Environment.CurrentDirectory.Length + 1);
                Invalidate();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new VosmerkaEntities1())
            {
                try
                {
                    Material material = null;
                    if (CurrentMaterial.ID != 0)
                    {
                        material = context.Material.Find(CurrentMaterial.ID);
                    }
                    else
                    {
                        material = new Material();
                    }
                    if (material != null)
                    {
                        material.Title = CurrentMaterial.Title;
                        material.CountInPack = CurrentMaterial.CountInPack;
                        material.MaterialTypeID = CurrentMaterial.MaterialType.ID;
                        material.CountInStock = CurrentMaterial.CountInStock;
                        material.MinCount = CurrentMaterial.MinCount;
                        material.Unit = CurrentMaterial.Unit;
                        material.Description = CurrentMaterial.Description;
                        material.Cost = CurrentMaterial.Cost;
                        material.Image = CurrentMaterial.Image;
                        if (material.ID == 0)
                        {
                            context.Material.Add(material);
                        }
                        else
                        {
                            context.Material.AddOrUpdate(material);
                        }
                        if (context.SaveChanges() > 0)
                        {
                            DialogResult = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null)
                    {
                        MessageBox.Show(ex.InnerException.Message);
                    }
                    else
                    {
                        MessageBox.Show(ex.Message);

                    }
                }
            }
        }

        private void del_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new VosmerkaEntities1())
            {
                try
                {
                    var material = context.Material.Find(CurrentMaterial.ID);
                    context.Material.Remove(material);
                    if (context.SaveChanges() > 0)
                    {
                        DialogResult = true;
                    }
                }
                catch (Exception ex)
                {
                    if (ex.InnerException != null)
                    { MessageBox.Show(ex.InnerException.Message); }
                    else
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
    }
}
