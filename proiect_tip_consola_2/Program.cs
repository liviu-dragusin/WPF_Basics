using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_tip_consola
{

    internal class Program
    {

        // Student class with properties for name and grade
        public class Student
        {
            public string name { get; set; }
            public float grade { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <param name="grade"></param>
            public Student(string name, float grade)
            {
                this.name = name;
                this.grade = grade;
            }

        }

        //menu 
        public static void menu()
        {
            Console.WriteLine("Menu:                                         (just enter the number)");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Display Students");
            Console.WriteLine("3. Export the list of students");
            Console.WriteLine("4. Exit");
            Console.WriteLine();
            Console.WriteLine("Enter your choice:");

        }

        //export to csv
        public static void ExportToCsv(List<Student> students, string filePath)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Name,Grade");

            foreach (Student student in students)
            {
                var newLine = $"{student.name},{student.grade}";
                csv.AppendLine(newLine);
            }
            System.IO.File.WriteAllText(filePath, csv.ToString());
        }

        //sort students descending by grade
        public static List<Student> StudentsSorted(List<Student> students)
        {
            try
            {
                if (students.Count == 0)
                {
                    throw new ArgumentException("Lista de studenti este goala");
                }

                return students.OrderByDescending(s => s.grade).ToList();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                return new List<Student>(); 
            }
        }

        //display students
        public static void DiplayStudents(List<Student> students, int numberOfstudents)
        {

            if (numberOfstudents > students.Count)
            {
                Console.WriteLine("There are not enough students to display the requested number. Displaying all available students.");
                numberOfstudents = students.Count;
            }

            Console.WriteLine("List of Students:");
            Console.WriteLine("#   | Name                    | Grade");
            Console.WriteLine("-------------------------------------");
            for (int i = 0; i < numberOfstudents; i++)
            {
                Console.WriteLine($"{i + 1,-3} | {students[i].name,-23} | {students[i].grade}");  //column formatting
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            string choice;

            Console.WriteLine("Student Top List Toll");

            while (true)
            {
                menu();

                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        string studentName;
                        float studentGrade;

                        Console.WriteLine();
                        while (true)
                        {
                            Console.Write("Enter student name: ");
                            studentName = Console.ReadLine();

                            if (!string.IsNullOrWhiteSpace(studentName))
                            {
                                break;
                            }

                            Console.WriteLine("Student name cannot be empty or just spaces. Please enter a valid name.");
                        }


                        while (true)
                        {
                            Console.Write("Enter student grade (0-10): ");
                            string input = Console.ReadLine();

                            input = input.Replace(',', '.');   //asta pentru a evita probleme in export csv 

                            bool success = float.TryParse(input, out studentGrade); //transformare din string in float

                            if (success && studentGrade >= 0 && studentGrade <= 10)
                            {
                                break;
                            }
                            else if (!success)
                            {
                                Console.WriteLine("Invalid input format. Please enter a numerical value (e.g., 8 or 9.5).");
                            }
                            else
                            {
                                Console.WriteLine("Invalid grade value. The grade must be between 0 and 10.");
                            }
                        }

                        Student newStudent = new Student(studentName, studentGrade);
                        students.Add(newStudent);
                        Console.WriteLine("Student added.");
                        Console.WriteLine();

                        break;
                    case "2":
                        string displayChoice;
                        int numberToDisplay;

                        Console.WriteLine("Do you want to display all the students?                 (just enter the number)");
                        Console.WriteLine("1. Yes");
                        Console.WriteLine("2. No");
                        displayChoice = Console.ReadLine();
                        Console.WriteLine();

                        if (displayChoice == "1")
                        { 
                            DiplayStudents(StudentsSorted(students), students.Count);
                        }
                        else
                        {
                            Console.WriteLine("How many do you want to display?");
                            string input = Console.ReadLine();
                            int.TryParse(input, out numberToDisplay);

                            DiplayStudents(StudentsSorted(students), numberToDisplay);
                            Console.WriteLine();
                        }
                        break;
                    case "3":
                        string filePath;

                        Console.WriteLine("Enter the file path to export the list (e.g., C:\\students.csv):");
                        filePath = Console.ReadLine();
                        filePath = filePath.Replace("\"", string.Empty);

                        ExportToCsv(StudentsSorted(students), filePath);
                        Console.WriteLine("Export completed.");
                        Console.WriteLine();

                        break;

                    case "4":
                        Console.WriteLine("Thanks for using our app");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        Console.WriteLine();
                        break;

                }
            }
        }
    }
}
