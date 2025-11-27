using proiect_tip_consola__MVVM_production.Models;
using proiect_tip_consola__MVVM_production.Store;

namespace proiect_tip_consola_MVVM_tests.Store
{
    [TestFixture]
    public class StudentsStoreTests
    {
        private StudentsStore _studentsStore;

        [SetUp]
        public void SetUp()
        {
            _studentsStore = new StudentsStore();
        }

        [Test]
        public void Constructor_CreatesEmptyStudentsList()
        {
            // Assert
            Assert.That(_studentsStore.Students, Is.Not.Null);
            Assert.That(_studentsStore.Students, Is.Empty);
        }

        [Test]
        public void AddStudent_AddsStudentToList()
        {
            // Arrange
            var student = new Student("John Doe", 85);

            // Act
            _studentsStore.AddStudent(student);

            // Assert
            Assert.That(_studentsStore.Students.Count(), Is.EqualTo(1));
            Assert.That(_studentsStore.Students, Contains.Item(student));
        }

        [Test]
        public void AddStudent_MultipleStudents_AddsAllToList()
        {
            // Arrange
            var student1 = new Student("John Doe", 85);
            var student2 = new Student("Jane Smith", 92);
            var student3 = new Student("Bob Johnson", 78);

            // Act
            _studentsStore.AddStudent(student1);
            _studentsStore.AddStudent(student2);
            _studentsStore.AddStudent(student3);

            // Assert
            Assert.That(_studentsStore.Students.Count(), Is.EqualTo(3));
            Assert.That(_studentsStore.Students, Contains.Item(student1));
            Assert.That(_studentsStore.Students, Contains.Item(student2));
            Assert.That(_studentsStore.Students, Contains.Item(student3));
        }

        [Test]
        public void AddStudent_RaisesStudentsChangedEvent()
        {
            // Arrange
            var student = new Student("John Doe", 85);
            bool eventRaised = false;
            _studentsStore.StudentsChanged += () => eventRaised = true;

            // Act
            _studentsStore.AddStudent(student);

            // Assert
            Assert.That(eventRaised, Is.True);
        }

        [Test]
        public void AddStudent_MultipleSubscribers_NotifiesAll()
        {
            // Arrange
            var student = new Student("John Doe", 85);
            int notificationCount = 0;
            _studentsStore.StudentsChanged += () => notificationCount++;
            _studentsStore.StudentsChanged += () => notificationCount++;

            // Act
            _studentsStore.AddStudent(student);

            // Assert
            Assert.That(notificationCount, Is.EqualTo(2));
        }

        [Test]
        public void Students_ReturnsIEnumerable()
        {
            // Arrange
            var student1 = new Student("John Doe", 85);
            var student2 = new Student("Jane Smith", 92);
            _studentsStore.AddStudent(student1);
            _studentsStore.AddStudent(student2);

            // Act
            var students = _studentsStore.Students;

            // Assert
            Assert.That(students, Is.InstanceOf<IEnumerable<Student>>());
            Assert.That(students.Count(), Is.EqualTo(2));
        }
    }
}
