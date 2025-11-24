using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Small_Inventory_MVVM.Models
{
    public class ProductID
    {
        public List<Product> Products { get; }

        public ProductID(List<Product> products)
        {
            Products = products;
        }

        public int GetId()
        {
            return Products.Count + 1;
        }
    }
}
