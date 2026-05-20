using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFJewery.ApplicationData;

namespace WPFJewery.classes
{
    internal class AppConnect
    {
        public static JewelryStoreEntities context = new JewelryStoreEntities();
    }
}
