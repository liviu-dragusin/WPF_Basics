using proiect_tip_consola__MVVM_production.Store;
using proiect_tip_consola__MVVM_production.ViewModels;
using System.ComponentModel;

namespace proiect_tip_consola_MVVM_tests.ViewModels
{
    [TestFixture]
    public class MainViewModelTests
    {
        private StudentsStore _studentsStore;
        private MainViewModel _mainViewModel;

        [SetUp]
        public void SetUp()
        {
            _studentsStore = new StudentsStore();
            _mainViewModel = new MainViewModel(_studentsStore);
        }

        [Test]
        public void Constructor_InitializesAllCommands()
        {
            // Assert
            Assert.That(_mainViewModel.AddStudentCommand, Is.Not.Null);
            Assert.That(_mainViewModel.DisplayStudentsCommand, Is.Not.Null);
            Assert.That(_mainViewModel.ExportTheListOfStudentsCommand, Is.Not.Null);
            Assert.That(_mainViewModel.ExitCommand, Is.Not.Null);
        }

        [Test]
        public void Name_SetAndGet_ReturnsCorrectValue()
        {
            // Arrange
            string name = "Test Name";

            // Act
            _mainViewModel.Name = name;

            // Assert
            Assert.That(_mainViewModel.Name, Is.EqualTo(name));
        }

        [Test]
        public void Name_WhenSet_RaisesPropertyChangedEvent()
        {
            // Arrange
            string propertyName = null;
            _mainViewModel.PropertyChanged += (sender, args) => propertyName = args.PropertyName;

            // Act
            _mainViewModel.Name = "Test Name";

            // Assert
            Assert.That(propertyName, Is.EqualTo("Name"));
        }

        [Test]
        public void Grade_SetAndGet_ReturnsCorrectValue()
        {
            // Arrange
            int grade = 85;

            // Act
            _mainViewModel.Grade = grade;

            // Assert
            Assert.That(_mainViewModel.Grade, Is.EqualTo(grade));
        }

        [Test]
        public void Grade_WhenSet_RaisesPropertyChangedEvent()
        {
            // Arrange
            string propertyName = null;
            _mainViewModel.PropertyChanged += (sender, args) => propertyName = args.PropertyName;

            // Act
            _mainViewModel.Grade = 90;

            // Assert
            Assert.That(propertyName, Is.EqualTo("Grade"));
        }

        [Test]
        public void GradeInput_WithValidInteger_UpdatesGrade()
        {
            // Act
            _mainViewModel.GradeInput = "75";

            // Assert
            Assert.That(_mainViewModel.Grade, Is.EqualTo(75));
        }

        [Test]
        public void GradeInput_WithInvalidString_DoesNotUpdateGrade()
        {
            // Arrange
            _mainViewModel.Grade = 50;

            // Act
            _mainViewModel.GradeInput = "invalid";

            // Assert
            Assert.That(_mainViewModel.Grade, Is.EqualTo(50));
        }

        [Test]
        public void GradeInput_GetReturnsGradeAsString()
        {
            // Arrange
            _mainViewModel.Grade = 85;

            // Act
            var result = _mainViewModel.GradeInput;

            // Assert
            Assert.That(result, Is.EqualTo("85"));
        }

        [Test]
        [TestCase("0", 0)]
        [TestCase("100", 100)]
        [TestCase("-10", -10)]
        [TestCase("999", 999)]
        public void GradeInput_WithVariousValidValues_UpdatesGrade(string input, int expected)
        {
            // Act
            _mainViewModel.GradeInput = input;

            // Assert
            Assert.That(_mainViewModel.Grade, Is.EqualTo(expected));
        }

        [Test]
        [TestCase("")]
        [TestCase("abc")]
        [TestCase("12.5")]
        [TestCase("12 34")]
        public void GradeInput_WithInvalidValues_DoesNotUpdateGrade(string input)
        {
            // Arrange
            int originalGrade = 50;
            _mainViewModel.Grade = originalGrade;

            // Act
            _mainViewModel.GradeInput = input;

            // Assert
            Assert.That(_mainViewModel.Grade, Is.EqualTo(originalGrade));
        }

        [Test]
        public void FilePath_SetAndGet_ReturnsCorrectValue()
        {
            // Arrange
            string filePath = @"C:\test\file.csv";

            // Act
            _mainViewModel.FilePath = filePath;

            // Assert
            Assert.That(_mainViewModel.FilePath, Is.EqualTo(filePath));
        }

        [Test]
        public void FilePath_WhenSet_RaisesPropertyChangedEvent()
        {
            // Arrange
            string propertyName = null;
            _mainViewModel.PropertyChanged += (sender, args) => propertyName = args.PropertyName;

            // Act
            _mainViewModel.FilePath = @"C:\test\file.csv";

            // Assert
            Assert.That(propertyName, Is.EqualTo("FilePath"));
        }

        [Test]
        public void MainViewModel_ImplementsINotifyPropertyChanged()
        {
            // Assert
            Assert.That(_mainViewModel, Is.InstanceOf<INotifyPropertyChanged>());
        }

        [Test]
        public void Constructor_WithNullStudentsStore_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => new MainViewModel(null));
        }
    }
}
