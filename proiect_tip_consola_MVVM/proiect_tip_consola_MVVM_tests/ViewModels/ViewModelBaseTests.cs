using proiect_tip_consola__MVVM_production.ViewModels;
using System.ComponentModel;

namespace proiect_tip_consola_MVVM_tests.ViewModels
{
    [TestFixture]
    public class ViewModelBaseTests
    {
        private TestViewModel _viewModel;

        // Concrete implementation for testing
        private class TestViewModel : ViewModelBase
        {
            private string _testProperty;

            public string TestProperty
            {
                get => _testProperty;
                set
                {
                    _testProperty = value;
                    OnPropertyChanged(nameof(TestProperty));
                }
            }

            public void RaisePropertyChanged(string propertyName)
            {
                OnPropertyChanged(propertyName);
            }
        }

        [SetUp]
        public void SetUp()
        {
            _viewModel = new TestViewModel();
        }

        [Test]
        public void ViewModelBase_ImplementsINotifyPropertyChanged()
        {
            // Assert
            Assert.That(_viewModel, Is.InstanceOf<INotifyPropertyChanged>());
        }

        [Test]
        public void OnPropertyChanged_RaisesPropertyChangedEvent()
        {
            // Arrange
            bool eventRaised = false;
            _viewModel.PropertyChanged += (sender, args) => eventRaised = true;

            // Act
            _viewModel.RaisePropertyChanged("TestProperty");

            // Assert
            Assert.That(eventRaised, Is.True);
        }

        [Test]
        public void OnPropertyChanged_PassesCorrectPropertyName()
        {
            // Arrange
            string propertyName = null;
            _viewModel.PropertyChanged += (sender, args) => propertyName = args.PropertyName;

            // Act
            _viewModel.RaisePropertyChanged("TestProperty");

            // Assert
            Assert.That(propertyName, Is.EqualTo("TestProperty"));
        }

        [Test]
        public void OnPropertyChanged_PassesCorrectSender()
        {
            // Arrange
            object sender = null;
            _viewModel.PropertyChanged += (s, args) => sender = s;

            // Act
            _viewModel.RaisePropertyChanged("TestProperty");

            // Assert
            Assert.That(sender, Is.EqualTo(_viewModel));
        }

        [Test]
        public void OnPropertyChanged_WithMultipleSubscribers_NotifiesAll()
        {
            // Arrange
            int notificationCount = 0;
            _viewModel.PropertyChanged += (sender, args) => notificationCount++;
            _viewModel.PropertyChanged += (sender, args) => notificationCount++;

            // Act
            _viewModel.RaisePropertyChanged("TestProperty");

            // Assert
            Assert.That(notificationCount, Is.EqualTo(2));
        }

        [Test]
        public void OnPropertyChanged_WithNoSubscribers_DoesNotThrow()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _viewModel.RaisePropertyChanged("TestProperty"));
        }

        [Test]
        public void Property_WhenSet_RaisesPropertyChangedEvent()
        {
            // Arrange
            string propertyName = null;
            _viewModel.PropertyChanged += (sender, args) => propertyName = args.PropertyName;

            // Act
            _viewModel.TestProperty = "New Value";

            // Assert
            Assert.That(propertyName, Is.EqualTo("TestProperty"));
        }

        [Test]
        public void Property_SetAndGet_ReturnsCorrectValue()
        {
            // Arrange
            string testValue = "Test Value";

            // Act
            _viewModel.TestProperty = testValue;

            // Assert
            Assert.That(_viewModel.TestProperty, Is.EqualTo(testValue));
        }

        [Test]
        public void PropertyChanged_Event_CanBeSubscribedAndUnsubscribed()
        {
            // Arrange
            int notificationCount = 0;
            PropertyChangedEventHandler handler = (sender, args) => notificationCount++;

            // Act
            _viewModel.PropertyChanged += handler;
            _viewModel.RaisePropertyChanged("TestProperty");
            
            _viewModel.PropertyChanged -= handler;
            _viewModel.RaisePropertyChanged("TestProperty");

            // Assert
            Assert.That(notificationCount, Is.EqualTo(1));
        }
    }
}
