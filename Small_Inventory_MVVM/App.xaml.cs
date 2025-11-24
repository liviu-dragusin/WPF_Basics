using Small_Inventory_MVVM.Stores;
using Small_Inventory_MVVM.ViewModels;
using System.Windows;

namespace Small_Inventory_MVVM
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            ProductsStore productsStore = new ProductsStore();
            NavigationStore navigationStore = new NavigationStore();

            navigationStore.CurrentViewModel = new ProductListViewModel(navigationStore, productsStore);

            MainWindow = new MainWindow()
            {
                DataContext = new MainViewModel(navigationStore)
            };

            MainWindow.Show();

            base.OnStartup(e);
        }
    }
}