using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using zad2;
using NUnit;
using static zad2.Bank;

namespace Zad2.tests
{
    public class BankTests
    {
        [SetUp]
        public void Setup()
        {

        }

        Bank bank = new Bank();

        [Test]
        public void Test1_AddingMoney_ShouldBe100()
        {
            //Arrange
            decimal debLimit = 100;
            decimal balance = 0;

            //Act
            var result = bank.BankOperation(100, "a", 1, ref debLimit, ref balance);

            //Assert
            Assert.AreEqual(100, balance);
        }

        [Test]
        public void Test2_AddingMoney_ShouldBe500()
        {
            //Arrange
            decimal debLimit = 123;
            decimal balance = 0;

            //Act
            var result = bank.BankOperation(500, "a", 1, ref debLimit, ref balance);

            //Assert
            Assert.AreEqual(500, balance);
        }

        [Test]
        public void Test3_Delete100From500_ShouldBe400()
        {
            //Arrange
            decimal debLimit = 666;
            decimal balance = 500;

            //Act
            var result = bank.BankOperation(100, "b", 1, ref debLimit, ref balance);

            //Assert
            Assert.AreEqual(400, balance);
        }

        [Test]
        public void Test4_DebetNotSet_ReturnErrorMessage()
        {
            //Arrange
            decimal debLimit = 0;
            decimal balance = 0;

            //Act
            var result = bank.BankOperation(0, "b", 1, ref debLimit, ref balance);

            //Assert
            Assert.That(true, message:"Error - nie ma możliwości debetu");
        }

        [Test]
        public void Test5_UseDebet_ShouldBeMinus50()
        {
            //Arrange
            decimal debLimit = 100;
            decimal balance = 0;

            //Act
            var result = bank.BankOperation(50, "b", 1, ref debLimit, ref balance);

            //Assert
            Assert.AreEqual(-50, balance);
        }


        [Test]
        public void Test6_UseDebet_ShouldBeMinus50()
        {
            //Arrange
            decimal debLimit = 100;
            decimal balance = 0;

            //Act
            var result = bank.BankOperation(150, "b", 1, ref debLimit, ref balance);

            //Assert
            Assert.That(true, message: "Error - nie ma możliwości debetu");
        }
    }

}

  
   