using proiect_tip_consola__MVVM_production.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace proiect_tip_consola__MVVM_production.Store
{
    public class StudentsStore
    {
        private List<Models.Student> students;

        public event Action StudentsChanged;

        public StudentsStore()
        {
            students = new List<Student>();
        }
        public IEnumerable<Student> Students => students;

        public void AddStudent(Student student)
        {
            students.Add(student);
            StudentsChanged?.Invoke();
        }
    }
}
