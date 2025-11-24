using NUnit.Framework;
using Wpf_basics;

namespace Wpf_basics.Tests
{
    [TestFixture]
    public class MainWindowLogicTests
    {
        private MainWindowLogic _logic;

        [SetUp]
        public void Setup()
        {
           _logic = new MainWindowLogic();
        }

        [Test]
        public void ApplyDescription_WithValidDescription_ReturnsDescription()
        {
             // Arrange
             string description = "Test Description";

             // Act
             var result = _logic.ApplyDescription(description);

             // Assert
             Assert.AreEqual("Test Description", result);
         }

        [Test]
         public void ApplyDescription_WithEmptyDescription_ReturnsNoDescription()
         {
             // Arrange
             string description = "";

             // Act
             var result = _logic.ApplyDescription(description);

             // Assert
             Assert.AreEqual("No Description", result);
         }

        [Test]
         public void CalculateMass_WithValidInputs_ReturnsCorrectMass()
         {
             // Arrange
             double length =10.0;
             double density =2.5;

             // Act
             var result = _logic.CalculateMass(length, density);

             // Assert
             Assert.AreEqual(25.0, result);
         }
    }
}