using System;

namespace Small_Inventory_MVVM.Models
{
    public class Product
    {
        public ProductID ProductID { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public ValueOfProduct Value { get; set; }

        public int Id => ProductID.GetId();
        public decimal TotalValue => Value.GetValue();

        public Product(ProductID productID, string name, int quantity, decimal price, ValueOfProduct value)
        {
            ProductID = productID;
            Name = name;
            Quantity = quantity;
            Price = price;
            Value = value;
        }
    }
}