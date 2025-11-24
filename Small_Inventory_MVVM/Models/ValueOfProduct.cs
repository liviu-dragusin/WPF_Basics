using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Small_Inventory_MVVM.Models
{
    public class ValueOfProduct
    {
        public int quantity { get; }
        public decimal price { get; }

        public ValueOfProduct(int quantity, decimal price)
        {
            this.quantity = quantity;
            this.price = price;
        }

        public decimal GetValue()
        {
            return quantity * price;
        }
    }
}
