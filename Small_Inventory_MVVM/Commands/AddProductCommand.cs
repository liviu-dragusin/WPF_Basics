using Small_Inventory_MVVM.Models;
using Small_Inventory_MVVM.Stores;
using Small_Inventory_MVVM.ViewModels;
using System;
using System.ComponentModel;
using System.Linq; // Necesar pentru .ToList()
using System.Threading.Tasks;
using System.Windows;
using Wpf_MVVM.Commands;

namespace Small_Inventory_MVVM.Commands
{
    public class AddProductCommand : AsyncCommandBase
    {
        private readonly ProductManageViewModel _viewModel;
        private readonly ProductsStore _productsStore;

        public AddProductCommand(ProductManageViewModel viewModel, ProductsStore productsStore)
        {
            _viewModel = viewModel;
            _productsStore = productsStore;

            _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        }

        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ProductManageViewModel.Name) ||
                e.PropertyName == nameof(ProductManageViewModel.Price))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter)
        {
            return !string.IsNullOrEmpty(_viewModel.Name) && _viewModel.Price > 0;
        }

        public override async Task ExecuteAsync(object? parameter)
        {
            try
            {
                var idGenerator = new ProductID(_productsStore.Products.ToList());

                var valueObject = new ValueOfProduct(_viewModel.Quantity, _viewModel.Price);

                var product = new Product(
                    idGenerator,       
                    _viewModel.Name,   
                    _viewModel.Quantity, 
                    _viewModel.Price,  
                    valueObject        
                );


                await _productsStore.AddProduct(product);

                MessageBox.Show("Successfully add a product.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);


                _viewModel.Name = string.Empty;
                _viewModel.Price = 0;
                _viewModel.Quantity = 0;

                
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }
    }
}