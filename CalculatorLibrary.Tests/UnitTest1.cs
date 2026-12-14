using System.Reflection;

namespace CalculatorLibrary.Tests
{
    [TestFixture]
    public class CalculatorTests
    {
        [Test]
        public void Add_ReturnsEight_WhenGivenFiveAndThree()
        {
            // Arrange
            Calculator calculator = new Calculator();
            int expectedResult = 8;

            // Act
            int actualResult = calculator.Add(5, 3);

            // Assert
            Assert.That(actualResult, Is.EqualTo(expectedResult));
        }
    }
}
