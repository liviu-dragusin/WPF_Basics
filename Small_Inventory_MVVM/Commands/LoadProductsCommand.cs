using Small_Inventory_MVVM.Stores;
using Small_Inventory_MVVM.ViewModels; 
using System;
using System.Threading.Tasks;
using Wpf_MVVM.Commands;

namespace Small_Inventory_MVVM.Commands
{
    public class LoadProductsCommand : AsyncCommandBase
    {
        private readonly ProductListViewModel _viewModel;
        private readonly ProductsStore _productsStore;

        public LoadProductsCommand(ProductListViewModel viewModel, ProductsStore productsStore)
        {
            _viewModel = viewModel;
            _productsStore = productsStore;
        }

        public override async Task ExecuteAsync(object? parameter)
        {
            _viewModel.IsLoading = true;
            try
            {
                await _productsStore.Load();
                _viewModel.UpdateProducts(_productsStore.Products);
            }
            catch (Exception) { }
            finally
            {
                _viewModel.IsLoading = false;
            }
        }
    }
}