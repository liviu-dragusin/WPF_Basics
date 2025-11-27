using proiect_tip_consola__MVVM_production.Models;
using proiect_tip_consola__MVVM_production.Store;
using proiect_tip_consola__MVVM_production.ViewModels;

namespace proiect_tip_consola_MVVM_tests.ViewModels
{
    [TestFixture]
    public class DisplayStudentsViewModelTests
    {
        private StudentsStore _studentsStore;
        private DisplayStudentsViewModel _viewModel;

        [SetUp]
        public void SetUp()
        {
            _studentsStore = new StudentsStore();
        }

        [Test]
        public void Constructor_WithEmptyStore_CreatesEmptyCollection()
        {
            // Act
            _viewModel = new DisplayStudentsViewModel(_studentsStore);

            // Assert
            Assert.That(_viewModel.Students, Is.Not.Null);
            Assert.That(_viewModel.Students, Is.Empty);
        }

        [Test]
        public void Constructor_WithStudentsInStore_LoadsAllStudents()
        {
            // Arrange
            var student1 = new Student("John Doe", 85);
            var student2 = new Student("Jane Smith", 92);
            _studentsStore.AddStudent(student1);
            _studentsStore.AddStudent(student2);

            // Act
            _viewModel = new DisplayStudentsViewModel(_studentsStore);

            // Assert
            Assert.That(_viewModel.Students, Has.Count.EqualTo(2));
            Assert.That(_viewModel.Students[0].Name, Is.EqualTo("John Doe"));
            Assert.That(_viewModel.Students[0].Grade, Is.EqualTo(85));
            Assert.That(_viewModel.Students[1].Name, Is.EqualTo("Jane Smith"));
            Assert.That(_viewModel.Students[1].Grade, Is.EqualTo(92));
        }

        [Test]
        public void Students_IsObservableCollection()
        {
            // Act
            _viewModel = new DisplayStudentsViewModel(_studentsStore);

            // Assert
            Assert.That(_viewModel.Students, Is.InstanceOf<System.Collections.ObjectModel.ObservableCollection<Student>>());
        }

        [Test]
        public void Constructor_WithMultipleStudents_MaintainsOrder()
        {
            // Arrange
            var student1 = new Student("Alice", 70);
            var student2 = new Student("Bob", 85);
            var student3 = new Student("Charlie", 90);
            _studentsStore.AddStudent(student1);
            _studentsStore.AddStudent(student2);
            _studentsStore.AddStudent(student3);

            // Act
            _viewModel = new DisplayStudentsViewModel(_studentsStore);

            // Assert
            Assert.That(_viewModel.Students[0].Name, Is.EqualTo("Alice"));
            Assert.That(_viewModel.Students[1].Name, Is.EqualTo("Bob"));
            Assert.That(_viewModel.Students[2].Name, Is.EqualTo("Charlie"));
        }

        [Test]
        public void Students_Collection_IsIndependentFromStore()
        {
            // Arrange
            var student1 = new Student("John Doe", 85);
            _studentsStore.AddStudent(student1);
            _viewModel = new DisplayStudentsViewModel(_studentsStore);

            // Act
            var student2 = new Student("Jane Smith", 92);
            _studentsStore.AddStudent(student2);

            // Assert - ViewModel collection should not automatically update
            Assert.That(_viewModel.Students, Has.Count.EqualTo(1));
            Assert.That(_studentsStore.Students.Count(), Is.EqualTo(2));
        }
    }
}
