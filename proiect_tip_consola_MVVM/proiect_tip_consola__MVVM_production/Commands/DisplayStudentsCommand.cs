using proiect_tip_consola__MVVM_production.Store;
using proiect_tip_consola__MVVM_production.ViewModels;
using proiect_tip_consola__MVVM_production.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace proiect_tip_consola__MVVM_production.Commands
{
    public class DisplayStudentsCommand : CommandBase
    {
        // Fields
        private readonly StudentsStore StudentsStore;

        // Constructor
        public DisplayStudentsCommand(StudentsStore studentsStore) 
        {
            StudentsStore = studentsStore;
        }
        

        public override void Execute(object? parameter)
        {
            try
            {
                //Validation
                if (!StudentsStore.Students.Any())
                {
                    MessageBox.Show("There are no students to display.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Create and show the DisplayStudentsWindow
                var viewModel = new DisplayStudentsViewModel(StudentsStore);
                var window = new DisplayStudentsWindow(viewModel);
                window.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while displaying students: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
