using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace appDemka.AppData
{
    internal class AppConnect
    {
        public static ChudoObuvEntities model01 = new ChudoObuvEntities();
    }
    public partial class Products
    {
        public string ImagePath => string.IsNullOrEmpty(Image)
            ? "/Images/picture.png"
            : "/Images/" + Image.Trim();
        public string QuantityText =>
        "Количество: " + StockItems.Sum(x => x.Quantity ?? 0);
    }
}
