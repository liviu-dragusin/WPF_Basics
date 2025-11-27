using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using proiect_tip_consola__MVVM_production.Commands;
using proiect_tip_consola__MVVM_production.Models;
using proiect_tip_consola__MVVM_production.Store;

namespace proiect_tip_consola__MVVM_production.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private string name = string.Empty;
        private int grade;
        private string filePath = string.Empty;

        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public int Grade
        {
            get => grade;
            set
            {
                grade = value;
                OnPropertyChanged(nameof(Grade));
            }
        }

        public string GradeInput
        {
            get => grade.ToString();
            set
            {
                if (int.TryParse(value, out int result))
                {
                    grade = result;
                    OnPropertyChanged(nameof(Grade));
                    OnPropertyChanged(nameof(GradeInput));
                }
            }
        }

        public string FilePath
        {
            get => filePath;
            set
            {
                filePath = value;
                OnPropertyChanged(nameof(FilePath));
            }
        }

        // Commands
        public ICommand AddStudentCommand { get; }
        public ICommand DisplayStudentsCommand { get; }
        public ICommand ExportTheListOfStudentsCommand { get; }
        public ICommand ExitCommand { get; }

        public MainViewModel(StudentsStore studentStore)
        {
            AddStudentCommand = new AddStudentCommand(studentStore, this);
            DisplayStudentsCommand = new DisplayStudentsCommand(studentStore);
            ExportTheListOfStudentsCommand = new ExportTheListOfStudentsCommand(studentStore,this);
            ExitCommand = new ExitCommand();
        }
    }
}
