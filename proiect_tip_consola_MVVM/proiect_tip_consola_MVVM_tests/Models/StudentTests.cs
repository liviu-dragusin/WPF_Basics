using proiect_tip_consola__MVVM_production.Models;

namespace proiect_tip_consola_MVVM_tests.Models
{
    [TestFixture]
    public class StudentTests
    {
        [Test]
        public void Constructor_WithValidParameters_CreatesStudent()
        {
            // Arrange
            string name = "John Doe";
            int grade = 85;

            // Act
            var student = new Student(name, grade);

            // Assert
            Assert.That(student.Name, Is.EqualTo(name));
            Assert.That(student.Grade, Is.EqualTo(grade));
        }

        [Test]
        public void Name_SetAndGet_ReturnsCorrectValue()
        {
            // Arrange
            var student = new Student("Initial Name", 70);
            string newName = "Updated Name";

            // Act
            student.Name = newName;

            // Assert
            Assert.That(student.Name, Is.EqualTo(newName));
        }

        [Test]
        public void Grade_SetAndGet_ReturnsCorrectValue()
        {
            // Arrange
            var student = new Student("John Doe", 70);
            int newGrade = 95;

            // Act
            student.Grade = newGrade;

            // Assert
            Assert.That(student.Grade, Is.EqualTo(newGrade));
        }

        [Test]
        [TestCase("", 50)]
        public void Constructor_WithEmptyName_CreatesStudent(string name, int grade)
        {
            // Act
            var student = new Student(name, grade);

            // Assert
            Assert.That(student.Name, Is.EqualTo(name));
            Assert.That(student.Grade, Is.EqualTo(grade));
        }

        [Test]
        public void Constructor_WithNullName_CreatesStudent()
        {
            // Act
            var student = new Student(null, 50);

            // Assert
            Assert.That(student.Name, Is.Null);
            Assert.That(student.Grade, Is.EqualTo(50));
        }

        [Test]
        [TestCase(0)]
        [TestCase(100)]
        [TestCase(-10)]
        [TestCase(150)]
        public void Constructor_WithVariousGrades_CreatesStudent(int grade)
        {
            // Arrange
            string name = "Test Student";

            // Act
            var student = new Student(name, grade);

            // Assert
            Assert.That(student.Grade, Is.EqualTo(grade));
        }
    }
}
