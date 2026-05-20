using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Vosmerka
{
    public partial class Material
    {
    }
}

namespace Vosmerka.WindowsApp
{
    public partial class MaterialWindow : Window
    {
        private string _FindName = "";
        private int typeFiltr = 0;
        private IEnumerable<Material> Materials2;
        public List<MaterialType> TypeList { get; set; }

        public MaterialWindow()
        {
            InitializeComponent();
            Refresh();
            this.DataContext = this;
            TypeList = classes.Core._context.MaterialType.ToList();
            TypeList.Insert(0, new MaterialType { Title = "Все типы продукции" });
        }

        public void Refresh()
        {
            IEnumerable<Material> filteredMaterials = classes.Core._context.Material.ToList();

            if (typeFiltr > 0)
            {
                filteredMaterials = filteredMaterials.Where(p => p.MaterialTypeID == typeFiltr);
            }

            if (!string.IsNullOrEmpty(_FindName))
            {
                filteredMaterials = filteredMaterials.Where(
                    p => p.Title.IndexOf(_FindName, StringComparison.OrdinalIgnoreCase) >= 0 ||
                         p.Description.IndexOf(_FindName, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            Materials2 = filteredMaterials.ToList();
            MaterialLV.ItemsSource = Materials2;
        }

        private void FindName_SelectionChanged(object sender, RoutedEventArgs e)
        {
            _FindName = findName.Text;
            Refresh();
        }

        private void FiltrCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            typeFiltr = FiltrCmb.SelectedItem is MaterialType selectedType ? selectedType.ID : 0;
            Refresh();
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
        }

        private void PrevPage_Click(object sender, RoutedEventArgs e)
        {
        }

        private void MaterialsLV_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var NewEditWindow = new EditMaterial(MaterialLV.SelectedItem as Material);
            if ((bool)NewEditWindow.ShowDialog())
            {
                using (var context = new VosmerkaEntities1())
                {
                    var r = context.Material.Include(m => m.MaterialType).Include(m => m.ProductMaterial).ToList();

                }
                Refresh();
            }
        }

        private void newMaterial_Click(object sender, RoutedEventArgs e)
        {
            var NewEditWindow = new EditMaterial(new Material());
            if ((bool)NewEditWindow.ShowDialog())
            {
                using (var context = new VosmerkaEntities1())
                {
                    var r = context.Material.Include(m => m.MaterialType).Include(m => m.ProductMaterial).ToList();
                    MaterialLV.ItemsSource = r.ToList();

                }
                Refresh();
            }
        }
    }
}