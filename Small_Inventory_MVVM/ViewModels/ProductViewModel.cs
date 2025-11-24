using Small_Inventory_MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Small_Inventory_MVVM.ViewModels
{
    public class ProductViewModel : ViewModelBase
    {
        private Product product; 

        public string ProductID => product.ProductID.GetId().ToString();
        public string Name => product.Name;
        public string Quantity => product.Quantity.ToString();
        public string Price => product.Price.ToString("C");

        public ProductViewModel(Product product)
        {
            this.product = product;
        }
    }
}
