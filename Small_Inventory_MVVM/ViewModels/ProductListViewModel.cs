using Small_Inventory_MVVM.Commands;
using Small_Inventory_MVVM.Models;
using Small_Inventory_MVVM.Stores;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace Small_Inventory_MVVM.ViewModels
{
    public class ProductListViewModel : ViewModelBase
    {
        private readonly ProductsStore _productsStore;
        private readonly NavigationStore _navigationStore;

        // 1. Proprietatea PRODUCTS (Lipsește la tine)
        private readonly ObservableCollection<Product> _products;
        public IEnumerable<Product> Products => _products;

        // 2. Proprietatea ISLOADING (Lipsește la tine)
        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }

        // 3. Proprietatea TOTALVALUE (Lipsește la tine)
        private decimal _totalInventoryValue;
        public decimal TotalInventoryValue
        {
            get => _totalInventoryValue;
            set
            {
                _totalInventoryValue = value;
                OnPropertyChanged(nameof(TotalInventoryValue));
            }
        }

        // Comenzile
        public ICommand LoadProductsCommand { get; }
        public ICommand ManageProductCommand { get; }

        // 4. CONSTRUCTORUL (Trebuie să aibă 2 argumente)
        public ProductListViewModel(NavigationStore navigationStore, ProductsStore productsStore)
        {
            _navigationStore = navigationStore;
            _productsStore = productsStore;
            _products = new ObservableCollection<Product>();

            _productsStore.ProductsChanged += OnProductsChanged;

            // Comanda de încărcare a datelor
            LoadProductsCommand = new LoadProductsCommand(this, _productsStore);

            // Comanda de navigare
            ManageProductCommand = new NavigateCommand<ProductManageViewModel>(
                _navigationStore,
                () => new ProductManageViewModel(_navigationStore,_productsStore)
            );

            // Încărcăm datele la start
            if (LoadProductsCommand.CanExecute(null))
            {
                LoadProductsCommand.Execute(null);
            }
        }

        private void OnProductsChanged()
        {
            LoadProductsCommand.Execute(null);
        }

        // 5. Metoda UPDATEPRODUCTS (Lipsește la tine)
        public void UpdateProducts(IEnumerable<Product> products)
        {
            _products.Clear();
            foreach (var product in products)
            {
                _products.Add(product);
            }
            CalculeazaTotal();
        }

        private void CalculeazaTotal()
        {
            if (_products.Any())
            {
                TotalInventoryValue = _products.Sum(p => p.TotalValue);
            }
        }
    }
}