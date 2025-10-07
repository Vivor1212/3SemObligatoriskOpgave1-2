using Microsoft.VisualStudio.TestTools.UnitTesting;
using Sem3Library;
using System;
using Sem3Library;

namespace Sem3Library.Tests;


    [TestClass]
    public sealed class TrophyTests
    {
        //Test der viser at Competetion property fungerer som den skal og er på grænsen af hvad der er tilladt
        [TestMethod]
        public void Test_Competetion_Valid()
        {
            // Arrange
            var trophy = new Trophy();
            // Act
            trophy.Competetion = "ABC";
            // Assert
            Assert.AreEqual("ABC", trophy.Competetion);
        }

        //Test der viser at null ikke er tilladt i Competetion property
        [TestMethod]
        public void Test_Competetion_Null_Exception()
        {
            // Arrange
            var trophy = new Trophy();
            // Act & Assert
            Assert.ThrowsException<ArgumentNullException>(() => trophy.Competetion = null);
        }

        //Test der viser at Competetion property ikke må være under 3 karakterer
        [DataTestMethod]
        [DataRow("")]
        [DataRow("A")]
        [DataRow("AB")]
        public void Test_Competetion_TooShort_Exception(string competetion)
        {
            // Arrange
            var trophy = new Trophy();
            // Act+Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => trophy.Competetion = competetion);
        }

        //Test der viser at Year property fungerer som den skal og er på grænsen af hvad der er tilladt
        //Her bruger jeg DataTestMethod og DataRow til at teste flere værdier på samme tid så jeg rammer begge værdier inden for det tilladte.
        [DataTestMethod]
        [DataRow(1970)]
        [DataRow(2000)]
        [DataRow(2025)]
        public void Test_Year_Valid(int årstal)
        {
            // Arrange
            var trophy = new Trophy();
            // Act
            trophy.Year = årstal;
            // Assert
            Assert.AreEqual(årstal, trophy.Year);
        }

        //Test der viser at Year property ikke må være under 1970 eller over 2025
        //jeg bruger igen DataTestMethod og DataRow til at teste flere værdier på samme tid så jeg rammer begge værdier der grænser op til det tilladte.
        [DataTestMethod]
        [DataRow(1969)]
        [DataRow(2026)]
        public void Test_Year_OutOfRange_Exception(int årstal)
        {
            // Arrange
            var trophy = new Trophy();
            // Act + Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => trophy.Year = årstal);
        }

    }

