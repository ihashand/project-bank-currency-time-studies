using Moq;
using NUnit.Framework;
using static zad2.Bank;

namespace Zad2.tests
{
    public class KantorTests
    {
        private Mock<Kantor> kantor;

        [SetUp]
        public void Setup()
        {
            kantor = new Mock<Kantor>();
        }

        [Test]
        public void Test1_DollarCurrencyChange_ShouldBe10()
        {
            //Arrange
            kantor.Setup(x => x.getDolar(1)).Returns(10);

            //Act
            var result = kantor.Object.getDolar(1);
            
            //Assert
            Assert.AreEqual(10, result);
        }

        [Test]
        public void Test2_FuntCurrencyChange_ShouldBe66()
        {
            //Arrange
            kantor.Setup(x => x.getFunt(1)).Returns(66);

            //Act
            var result = kantor.Object.getFunt(1);

            //Assert
            Assert.AreEqual(66, result);
        }

        [Test]
        public void Test3_EuroCurrencyChange_ShouldBe321321()
        {
            //Arrange
            kantor.Setup(x => x.getEuro(1)).Returns(321321);

            //Act
            var result = kantor.Object.getEuro(1);

            //Assert
            Assert.AreEqual(321321, result);
        }
    }
}
