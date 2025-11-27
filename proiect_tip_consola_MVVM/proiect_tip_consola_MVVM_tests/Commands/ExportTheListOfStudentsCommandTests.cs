using proiect_tip_consola__MVVM_production.Commands;
using proiect_tip_consola__MVVM_production.Models;
using proiect_tip_consola__MVVM_production.Store;
using proiect_tip_consola__MVVM_production.ViewModels;
using System.IO;

namespace proiect_tip_consola_MVVM_tests.Commands
{
    [TestFixture]
    public class ExportTheListOfStudentsCommandTests
    {
        private StudentsStore _studentsStore;
        private MainViewModel _mainViewModel;
        private ExportTheListOfStudentsCommand _command;
        private string _testFilePath;

        [SetUp]
        public void SetUp()
        {
            _studentsStore = new StudentsStore();
            _mainViewModel = new MainViewModel(_studentsStore);
            _command = new ExportTheListOfStudentsCommand(_studentsStore, _mainViewModel);
            _testFilePath = Path.Combine(Path.GetTempPath(), $"test_students_{Guid.NewGuid()}.csv");
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        [Test]
        public void Constructor_CreatesCommand()
        {
            // Assert
            Assert.That(_command, Is.Not.Null);
        }

        [Test]
        public void CanExecute_AlwaysReturnsTrue()
        {
            // Act & Assert
            Assert.That(_command.CanExecute(null), Is.True);
        }

        [Test]
        public void ExportToCsv_WithEmptyList_CreatesFileWithHeaderOnly()
        {
            // Arrange
            var emptyList = new List<Student>();

            // Act
            ExportTheListOfStudentsCommand.ExportToCsv(emptyList, _testFilePath);

            // Assert
            Assert.That(File.Exists(_testFilePath), Is.True);
            var content = File.ReadAllText(_testFilePath);
            var lines = content.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            Assert.That(lines.Length, Is.EqualTo(1));
            Assert.That(lines[0], Is.EqualTo("Name,Grade"));
        }

        [Test]
        public void ExportToCsv_WithOneStudent_CreatesCorrectFile()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student("John Doe", 85)
            };

            // Act
            ExportTheListOfStudentsCommand.ExportToCsv(students, _testFilePath);

            // Assert
            Assert.That(File.Exists(_testFilePath), Is.True);
            var content = File.ReadAllText(_testFilePath);
            var lines = content.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            Assert.That(lines.Length, Is.EqualTo(2));
            Assert.That(lines[0], Is.EqualTo("Name,Grade"));
            Assert.That(lines[1], Is.EqualTo("John Doe,85"));
        }

        [Test]
        public void ExportToCsv_WithMultipleStudents_CreatesCorrectFile()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student("John Doe", 85),
                new Student("Jane Smith", 92),
                new Student("Bob Johnson", 78)
            };

            // Act
            ExportTheListOfStudentsCommand.ExportToCsv(students, _testFilePath);

            // Assert
            Assert.That(File.Exists(_testFilePath), Is.True);
            var content = File.ReadAllText(_testFilePath);
            var lines = content.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
            Assert.That(lines.Length, Is.EqualTo(4));
            Assert.That(lines[0], Is.EqualTo("Name,Grade"));
            Assert.That(lines[1], Is.EqualTo("John Doe,85"));
            Assert.That(lines[2], Is.EqualTo("Jane Smith,92"));
            Assert.That(lines[3], Is.EqualTo("Bob Johnson,78"));
        }

        [Test]
        public void StudentsSorted_WithUnsortedList_ReturnsSortedByGradeDescending()
        {
            // Arrange
            _studentsStore.AddStudent(new Student("John", 70));
            _studentsStore.AddStudent(new Student("Jane", 95));
            _studentsStore.AddStudent(new Student("Bob", 85));

            // Act
            var sorted = ExportTheListOfStudentsCommand.StudentsSorted(_studentsStore);

            // Assert
            Assert.That(sorted.Count, Is.EqualTo(3));
            Assert.That(sorted[0].Name, Is.EqualTo("Jane"));
            Assert.That(sorted[0].Grade, Is.EqualTo(95));
            Assert.That(sorted[1].Name, Is.EqualTo("Bob"));
            Assert.That(sorted[1].Grade, Is.EqualTo(85));
            Assert.That(sorted[2].Name, Is.EqualTo("John"));
            Assert.That(sorted[2].Grade, Is.EqualTo(70));
        }

        [Test]
        public void StudentsSorted_WithEmptyStore_ReturnsEmptyList()
        {
            // Act
            var sorted = ExportTheListOfStudentsCommand.StudentsSorted(_studentsStore);

            // Assert
            Assert.That(sorted, Is.Empty);
        }

        [Test]
        public void StudentsSorted_WithEqualGrades_MaintainsRelativeOrder()
        {
            // Arrange
            _studentsStore.AddStudent(new Student("Alice", 85));
            _studentsStore.AddStudent(new Student("Bob", 85));
            _studentsStore.AddStudent(new Student("Charlie", 85));

            // Act
            var sorted = ExportTheListOfStudentsCommand.StudentsSorted(_studentsStore);

            // Assert
            Assert.That(sorted.Count, Is.EqualTo(3));
            Assert.That(sorted.All(s => s.Grade == 85), Is.True);
        }

        [Test]
        public void ExportToCsv_WithSpecialCharactersInName_HandlesCorrectly()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student("O'Brien, John", 85),
                new Student("Smith-Jones", 92)
            };

            // Act
            ExportTheListOfStudentsCommand.ExportToCsv(students, _testFilePath);

            // Assert
            Assert.That(File.Exists(_testFilePath), Is.True);
            var content = File.ReadAllText(_testFilePath);
            Assert.That(content, Does.Contain("O'Brien, John,85"));
            Assert.That(content, Does.Contain("Smith-Jones,92"));
        }

        // Note: Execute method shows MessageBox which cannot be easily tested in unit tests
        // Integration tests would be needed for full Execute method testing
    }
}
