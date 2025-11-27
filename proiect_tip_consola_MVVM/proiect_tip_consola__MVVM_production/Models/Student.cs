using System;
using System.Collections.Generic;
using System.Text;

namespace proiect_tip_consola__MVVM_production.Models
{
    public class Student
    {
        //Fields
        public string Name { get; set; }
        public int Grade { get; set; }

        //Constructor
        public Student(string name, int grade)
        {
            Name = name;
            Grade = grade;
        }

    }
}
