using Small_Inventory_MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Small_Inventory_MVVM.Stores
{
    public class ProductsStore
    {
        private  List<Product> _products;

        public event Action? ProductsChanged;

        public ProductsStore()
        {
            _products = new List<Product>();
        }

        public IEnumerable<Product> Products => _products;

        public async Task Load()
        {

            if (!_products.Any())
            {
                await Task.Delay(500); 
            }
        }

        public async Task AddProduct(Product product)
        {

            _products.Add(product);

            ProductsChanged?.Invoke();

            await Task.CompletedTask;
        }

        public async Task DeleteProduct(Product product)
        {
            if (_products.Contains(product))
            {
                _products.Remove(product);
                ProductsChanged?.Invoke();
            }

            await Task.CompletedTask;
        }
    }
}