using Small_Inventory_MVVM.Commands;
using Small_Inventory_MVVM.Stores;
using System.Windows.Input;

namespace Small_Inventory_MVVM.ViewModels
{
    public class ProductManageViewModel : ViewModelBase
    {
        private string _name = string.Empty;
        private decimal _price;
        private int _quantity;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(nameof(Price)); }
        }

        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(nameof(Quantity)); }
        }

        // 2. Comenzile pentru butoane
        public ICommand SubmitCommand { get; }
        public ICommand? CancelCommand { get; }

        // 3. Constructorul
        public ProductManageViewModel(NavigationStore navigationStore, ProductsStore productsStore)
        {
            SubmitCommand = new AddProductCommand(this, productsStore);

            // AICI E LOGICA PENTRU BACK:
            // Când dăm Cancel, navigăm înapoi la ProductListViewModel
            CancelCommand = new NavigateCommand<ProductListViewModel>(
                navigationStore,
                () => new ProductListViewModel(navigationStore, productsStore)
            );
        }
    }
}