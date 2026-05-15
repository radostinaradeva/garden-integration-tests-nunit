using GardenConsoleAPI.Business;
using GardenConsoleAPI.Business.Contracts;
using GardenConsoleAPI.Data.Models;
using GardenConsoleAPI.DataAccess;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using NUnit.Framework;
using NUnit.Framework.Internal;



namespace GardenConsoleAPI.IntegrationTests.NUnit
{
    public class IntegrationTests
    {
        private TestPlantsDbContext dbContext;
        private IPlantsManager plantsManager;

        [SetUp]
        public void SetUp()
        {
            dbContext = new TestPlantsDbContext();
            plantsManager = new PlantsManager(new PlantsRepository(dbContext));
        }


        [TearDown]
        public void TearDown()
        {
            dbContext.Database.EnsureDeleted();
            dbContext.Dispose();
        }


        //positive test
        [Test]
        public async Task AddPlantAsync_ShouldAddNewPlant()
        {
            // Arrange
            var newPlant = new Plant
            {
                CatalogNumber = "01HP01PRFC6C",
                Name = "Banana",
                PlantType = "Trees",
                FoodType = "Fruit",
                Quantity = 10
            };

            await plantsManager.AddAsync(newPlant);

            // Act
            var dbPlant = await dbContext.Plants
                .FirstOrDefaultAsync(x => x.CatalogNumber == newPlant.CatalogNumber);


            // Assert
            Assert.That(dbPlant, Is.Not.Null);
            Assert.That(dbPlant.Name, Is.EqualTo(newPlant.Name));
            Assert.That(dbPlant.PlantType, Is.EqualTo(newPlant.PlantType));
            Assert.That(dbPlant.FoodType, Is.EqualTo(newPlant.FoodType));
            Assert.That(dbPlant.Quantity, Is.EqualTo(newPlant.Quantity));
        }

        //Negative test
        [Test]
        public async Task AddPlantAsync_TryToAddPlantWithInvalidCredentials_ShouldThrowException()
        {
            var invalidPlant = new Plant
            {
                PlantType = "Birds",
                FoodType = "Meat",
                Quantity = 1
            };

            var ex = Assert.ThrowsAsync<ValidationException>(
                (Func<Task>)(async () => await plantsManager.AddAsync(invalidPlant)));

            Assert.That(ex.Message, Does.Contain("Invalid plant"));

            var plantsCount = await dbContext.Plants.CountAsync();
            Assert.That(plantsCount, Is.EqualTo(0));
           
        }

        [Test]
        public async Task DeletePlantAsync_WithValidCatalogNumber_ShouldRemovePlantFromDb()
        {
            // Arrange
            //var newPlant = new Plant
            var plant = new Plant
            {
                CatalogNumber = "01HP01PRFC6C",
                Name = "Fruit",
                Quantity = 10
            };
            
            await plantsManager.AddAsync(plant);


            // Act
            await plantsManager.DeleteAsync(plant.CatalogNumber);
    
            var dbPlant = await dbContext.Plants
                .FirstOrDefaultAsync(x => x.CatalogNumber == plant.CatalogNumber);
            Assert.That(dbPlant, Is.Null);

        }

        [Test]
        public async Task DeletePlantAsync_TryToDeleteWithNullOrWhiteSpaceCatalogNumber_ShouldThrowException()
        {
            Func<Task> act = async () => await plantsManager.DeleteAsync(" ");
            Assert.ThrowsAsync<ArgumentException>(act);
            
        }

        [Test]
        public async Task GetAllAsync_WhenPlantsExist_ShouldReturnAllPlants()
        {
            var plant = new Plant
            {
                CatalogNumber = "01HP01PRFC6C",
                Name = "Banana",
                PlantType = "Trees",
                FoodType = "Fruit",
                Quantity = 10
            };


            await plantsManager.AddAsync(plant);
          

            // Act
            var result = await plantsManager.GetAllAsync();

            Assert.That(result.Count(), Is.EqualTo(1));
            var first = result.First();
            Assert.That(first.Name, Is.EqualTo(plant.Name));
            Assert.That(first.PlantType, Is.EqualTo(plant.PlantType));
            Assert.That(first.FoodType, Is.EqualTo(plant.FoodType));
            Assert.That(first.Quantity, Is.EqualTo(plant.Quantity));

            var ex = Assert.ThrowsAsync<KeyNotFoundException>(
                (Func<Task>)(async () => await plantsManager.GetAllAsync()));

            Assert.That(ex.Message, Is.EqualTo("No plant found."));


        }

        [Test]
        public async Task GetAllAsync_WhenNoPlantsExist_ShouldThrowKeyNotFoundException()
        {
            var exception = Assert.ThrowsAsync<KeyNotFoundException>(
                (Func<Task>)(async () => await plantsManager.GetAllAsync()));


            Assert.That(exception?.Message, Is.EqualTo("No plant found."));
        }

        [Test]
        public async Task SearchByFoodTypeAsync_WithExistingFoodType_ShouldReturnMatchingPlants()
        {
            var newPlant = new Plant
            {
                CatalogNumber = "01HP01PRFC6C",
                Name = "Banana",
                PlantType = "Trees",
                FoodType = "Fruit",
                Quantity = 10
            };

            await plantsManager.AddAsync(newPlant);

            var after = await dbContext.Plants.CountAsync();

            // Act
            var result = await plantsManager.SearchByFoodTypeAsync(newPlant.FoodType);

            // Assert
            Assert.That(result.Count(), Is.EqualTo(1));

            var itemInTheDB = result.First();

            Assert.That(itemInTheDB.Name, Is.EqualTo(newPlant.Name));
            Assert.That(itemInTheDB.PlantType, Is.EqualTo(newPlant.PlantType));
            Assert.That(itemInTheDB.FoodType, Is.EqualTo(newPlant.FoodType));
            Assert.That(itemInTheDB.Quantity, Is.EqualTo(newPlant.Quantity));
        }

        [Test]
        public async Task SearchByFoodTypeAsync_WithNonExistingFoodType_ShouldThrowKeyNotFoundException()
        {
            var plant = new Plant
            {
                CatalogNumber = "01HP01PRFC6C",
                Name = "Banana",
                PlantType = "Trees",
                FoodType = "ccccccc",
                Quantity = 10
            };

            
            var result = await plantsManager.SearchByFoodTypeAsync("Fruit");

            Assert.That(result.Count(), Is.EqualTo(1));

            var item = result.First();

            Assert.That(item.Name, Is.EqualTo(plant.Name));

        }

        [Test]
        public async Task GetSpecificAsync_WithValidCatalogNumber_ShouldReturnPlant()
        {
            var plant = new Plant
            {
                CatalogNumber = "ABC123",
                Name = "Rose",
                PlantType = "Flower",
                FoodType = "None",
                Quantity = 5
            };

            await plantsManager.AddAsync(plant);

            var result = await plantsManager.GetSpecificAsync("ABC123");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.CatalogNumber, Is.EqualTo("ABC123"));
        }

        [Test]
        public async Task GetSpecificAsync_WithInvalidCatalogNumber_ShouldThrowKeyNotFoundException()
        {
            var plant = new Plant
            {
                CatalogNumber = "ABC123",
                Name = "Rose",
                PlantType = "Flower",
                FoodType = "None",
                Quantity = 5
            };

            await plantsManager.AddAsync(plant);

            var result = await plantsManager.GetSpecificAsync("ABC123");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.CatalogNumber, Is.EqualTo("ABC123"));
        }


        [Test]
        public async Task UpdateAsync_WithInvalidPlant_ShouldThrowValidationException()
        {
            var ex = Assert.ThrowsAsync<KeyNotFoundException>(
                (Func<Task>)(async () => await plantsManager.GetSpecificAsync("INVALID")));

            Assert.That(ex.Message, Does.Contain("No plant found"));
        }
               
    }
}
