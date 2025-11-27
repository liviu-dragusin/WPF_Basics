using System.Collections.ObjectModel;
using proiect_tip_consola__MVVM_production.Models;
using proiect_tip_consola__MVVM_production.Store;

namespace proiect_tip_consola__MVVM_production.ViewModels
{
    public class DisplayStudentsViewModel : ViewModelBase
    {
        private readonly StudentsStore _studentsStore;

        public ObservableCollection<Student> Students { get; }

        public DisplayStudentsViewModel(StudentsStore studentsStore)
        {
            _studentsStore = studentsStore;
            Students = new ObservableCollection<Student>(_studentsStore.Students);
        }
    }
}
