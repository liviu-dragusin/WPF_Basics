using proiect_tip_consola__MVVM_production.Models;
using proiect_tip_consola__MVVM_production.Store;
using proiect_tip_consola__MVVM_production.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace proiect_tip_consola__MVVM_production.Commands
{
    public class AddStudentCommand : CommandBase
    {
        // Fields
        private readonly StudentsStore StudentsStore;
        private readonly MainViewModel MainViewModel;

        // Constructor
        public AddStudentCommand(StudentsStore studentsStore,MainViewModel mainViewModel) 
        {
            StudentsStore = studentsStore;
            MainViewModel = mainViewModel;
        }

        public override void Execute(object? parameter)
        {
            try
            {

                // Validations
                if (string.IsNullOrWhiteSpace(MainViewModel.Name))
                {
                    MessageBox.Show("Name cannot be empty.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(MainViewModel.Grade.ToString()))
                {
                    MessageBox.Show("Grade cannot be empty.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (MainViewModel.Grade <= 0 || MainViewModel.Grade > 10)
                {
                    MessageBox.Show("Grade must be between 0 and 10.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Create a new student
                Student student = new Student(
                    MainViewModel.Name,
                    MainViewModel.Grade
                    );

                // Add the student to the store
                StudentsStore.AddStudent(student);

                // Show success message
                MessageBox.Show("Successfully add a student.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Clear the input fields
                MainViewModel.Name = string.Empty;
                MainViewModel.Grade = 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
