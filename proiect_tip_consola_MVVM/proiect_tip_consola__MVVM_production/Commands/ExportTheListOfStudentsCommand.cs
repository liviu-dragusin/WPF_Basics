using proiect_tip_consola__MVVM_production.Models;
using proiect_tip_consola__MVVM_production.Store;
using proiect_tip_consola__MVVM_production.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace proiect_tip_consola__MVVM_production.Commands
{
    public class ExportTheListOfStudentsCommand : CommandBase
    {
        //Fields
        private readonly StudentsStore studentsStore;
        private readonly MainViewModel mainViewModel;

        //Constructor
        public ExportTheListOfStudentsCommand(StudentsStore studentsStore, MainViewModel mainViewModel)
        {
            this.studentsStore = studentsStore;
            this.mainViewModel = mainViewModel;
        }

        //Export to CSV method
        public static void ExportToCsv(IEnumerable<Student> students, string filePath)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Name,Grade");

            foreach (Student student in students)
            {
                var newLine = $"{student.Name},{student.Grade}";
                csv.AppendLine(newLine);
            }
            System.IO.File.WriteAllText(filePath, csv.ToString());
        }

        //Method to sort students by grade in descending order
        public static List<Student> StudentsSorted(StudentsStore studentsStore)
        {
            try
            {

                return studentsStore.Students.OrderByDescending(s => s.Grade).ToList();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                return new List<Student>();
            }
        }

        public override void Execute(object? parameter)
        {
            try
            {

                //Validation
                if(mainViewModel.FilePath == string.Empty)
                {
                    MessageBox.Show("Please provide a valid file path.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!studentsStore.Students.Any())
                {
                    MessageBox.Show("There are not students to show", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                //Exporting the sorted list of students to CSV
                string filePath = mainViewModel.FilePath;
                filePath = filePath.Replace("\"", string.Empty);
                ExportToCsv(StudentsSorted(studentsStore), filePath);

                MessageBox.Show("Export completed.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                //Clearing the input field
                mainViewModel.FilePath = string.Empty;

            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., log the error, show a message to the user, etc.)
                Console.WriteLine($"An error occurred while exporting the list of students: {ex.Message}");
            }
        }
    }
}
