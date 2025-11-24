using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Small_Inventory
{

    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public class Product
        {
            public int id { get; set; }
            public string name { get; set; }
            public int quantity { get; set; }
            public decimal price { get; set; }

            public decimal TotalValue
            {
                get { return quantity * price; }
            }

            public Product(int id, string name, int quantity, decimal price)
            {
                this.id = id;
                this.name = name;
                this.quantity = quantity;
                this.price = price;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ObservableCollection<Product> Products { get; set; }
        private int nextId = 1;

        public MainWindow()
        {
            InitializeComponent();
            Products = new ObservableCollection<Product>();
            Products.CollectionChanged += Products_CollectionChanged;
            this.DataContext = this;
        }

        private void Products_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(TotalInventoryValue));
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Product name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Invalid quantity. Please enter a non-negative integer.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0m)
            {
                MessageBox.Show("Invalid price. Please enter a non-negative decimal number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var product = new Product(nextId++, name.Trim(), quantity, price);
            Products.Add(product);

            Products_dataGrid.SelectedItem = product;
            Products_dataGrid.ScrollIntoView(product);

            txtName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
        }

        private void btnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (Products_dataGrid.SelectedItem is Product selected)
            {
                var result = MessageBox.Show($"Delete product '{selected.name}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    Products.Remove(selected);
                }
            }
            else
            {
                MessageBox.Show("Please select a product to delete.", "Delete Product", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public decimal TotalInventoryValue
        {
            get { return Products?.Sum(p => p.TotalValue) ?? 0m; }
        }
    }

}