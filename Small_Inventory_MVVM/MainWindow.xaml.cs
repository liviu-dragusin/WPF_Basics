using Small_Inventory_MVVM.Stores;
using Small_Inventory_MVVM.ViewModels;
using System.Windows;

namespace Small_Inventory_MVVM
{
    public partial class MainWindow : Window
    {
        private readonly ProductsStore _store;

        public MainWindow()
        {
            InitializeComponent();

        }
    }
}