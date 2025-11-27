using System.Windows;
using proiect_tip_consola__MVVM_production.ViewModels;

namespace proiect_tip_consola__MVVM_production.Views
{
    /// <summary>
    /// Interaction logic for DisplayStudentsWindow.xaml
    /// </summary>
    public partial class DisplayStudentsWindow : Window
    {
        public DisplayStudentsWindow(DisplayStudentsViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
