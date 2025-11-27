using proiect_tip_consola__MVVM_production.Commands;
using System.Windows.Input;

namespace proiect_tip_consola_MVVM_tests.Commands
{
    [TestFixture]
    public class ExitCommandTests
    {
        private ExitCommand _exitCommand;

        [SetUp]
        public void SetUp()
        {
            _exitCommand = new ExitCommand();
        }

        [Test]
        public void Constructor_CreatesCommand()
        {
            // Assert
            Assert.That(_exitCommand, Is.Not.Null);
        }

        [Test]
        public void ExitCommand_ImplementsICommand()
        {
            // Assert
            Assert.That(_exitCommand, Is.InstanceOf<ICommand>());
        }

        [Test]
        public void CanExecute_AlwaysReturnsTrue()
        {
            // Act & Assert
            Assert.That(_exitCommand.CanExecute(null), Is.True);
        }

        // Note: Execute method calls Application.Current.Shutdown() 
        // which cannot be easily tested in unit tests without WPF application context
        // This would require integration tests or mocking the Application
    }
}
