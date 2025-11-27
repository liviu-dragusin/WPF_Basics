using proiect_tip_consola__MVVM_production.Commands;
using System.Windows.Input;

namespace proiect_tip_consola_MVVM_tests.Commands
{
    [TestFixture]
    public class CommandBaseTests
    {
        private TestCommand _command;

        // Concrete implementation for testing
        private class TestCommand : CommandBase
        {
            public bool WasExecuted { get; private set; }
            public object? ExecuteParameter { get; private set; }

            public override void Execute(object? parameter)
            {
                WasExecuted = true;
                ExecuteParameter = parameter;
            }

            public void RaiseCanExecuteChanged()
            {
                OnCanExecuteChanged();
            }
        }

        [SetUp]
        public void SetUp()
        {
            _command = new TestCommand();
        }

        [Test]
        public void CommandBase_ImplementsICommand()
        {
            // Assert
            Assert.That(_command, Is.InstanceOf<ICommand>());
        }

        [Test]
        public void CanExecute_ByDefault_ReturnsTrue()
        {
            // Act
            bool result = _command.CanExecute(null);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void CanExecute_WithParameter_ReturnsTrue()
        {
            // Act
            bool result = _command.CanExecute("test parameter");

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public void Execute_CallsImplementation()
        {
            // Act
            _command.Execute(null);

            // Assert
            Assert.That(_command.WasExecuted, Is.True);
        }

        [Test]
        public void Execute_PassesParameter()
        {
            // Arrange
            var parameter = "test parameter";

            // Act
            _command.Execute(parameter);

            // Assert
            Assert.That(_command.ExecuteParameter, Is.EqualTo(parameter));
        }

        [Test]
        public void CanExecuteChanged_CanBeSubscribed()
        {
            // Arrange
            bool eventRaised = false;
            _command.CanExecuteChanged += (sender, args) => eventRaised = true;

            // Act
            _command.RaiseCanExecuteChanged();

            // Assert
            Assert.That(eventRaised, Is.True);
        }

        [Test]
        public void CanExecuteChanged_WithMultipleSubscribers_NotifiesAll()
        {
            // Arrange
            int notificationCount = 0;
            _command.CanExecuteChanged += (sender, args) => notificationCount++;
            _command.CanExecuteChanged += (sender, args) => notificationCount++;

            // Act
            _command.RaiseCanExecuteChanged();

            // Assert
            Assert.That(notificationCount, Is.EqualTo(2));
        }

        [Test]
        public void CanExecuteChanged_WithNoSubscribers_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _command.RaiseCanExecuteChanged());
        }
    }
}
