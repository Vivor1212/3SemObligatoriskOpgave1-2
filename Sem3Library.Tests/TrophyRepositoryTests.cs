using Microsoft.VisualStudio.TestTools.UnitTesting;
using Sem3Library;

namespace Sem3Library.Tests
{

    [TestClass]
    public class TrophyRepositoryTests
    {

        //Test der viser at Get metoden returnerer alle trophies
        [TestMethod]
        public void Test_Get_ReturnsAllTrophies()
        {
            // Arrange
            var repository = new TrophyRepository();
            // Act
            var trophies = repository.Get();
            // Assert
            Assert.AreEqual(5, trophies.Count);
        }

        //Test der viser at Get metoden returnerer trophies sorteret efter Year
        [TestMethod]
        public void Test_Get_SortedByYear()
        {
            // Arrange
            var repository = new TrophyRepository();
            // Act
            var trophies = repository.Get(sortBy: "Year");
            // Assert
            Assert.AreEqual(2016, trophies[0].Year);
            Assert.AreEqual(2020, trophies[4].Year);
        }

        //Test der viser at Update metoden opdaterer en trophy korrekt
        [TestMethod]
        public void Test_Update_UpdatesTrophy()
        {
            // Arrange
            var repository = new TrophyRepository();
            var trophyToUpdate = new Trophy { Id = 1, Competetion = "Updated Competition", Year = 2021 };
            // Act
            repository.Update(1, trophyToUpdate);
            var updatedTrophy = repository.Get().FirstOrDefault(t => t.Id == 1);
            // Assert
            Assert.IsNotNull(updatedTrophy);
            Assert.AreEqual("Updated Competition", updatedTrophy.Competetion);
            Assert.AreEqual(2021, updatedTrophy.Year);
        }

        //Test der viser Add metoden i mit repository fungerer korrekt
        [TestMethod]
        public void Test_Add_AddsTrophy()
        {
            // Arrange
            var repository = new TrophyRepository();
            var newTrophy = new Trophy { Competetion = "New Competition", Year = 2022 };
            // Act
            repository.Add(newTrophy);
            var trophies = repository.Get();
            // Assert
            Assert.AreEqual(6, trophies.Count);
            Assert.IsTrue(trophies.Any(t => t.Competetion == "New Competition" && t.Year == 2022));
        }
    }
}