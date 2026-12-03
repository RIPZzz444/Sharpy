using System;
using System.IO;
using System.Linq;
using Xunit;
using ChefSaladApp.Models.Other;
using ChefSaladApp.Models.Vegetables;
using ChefSaladApp.Services;

namespace ChefSaladApp.Tests
{
    public class SaladAndLoaderTests
    {
        [Fact]
        public void CalculateTotalCalories_ShouldSumAllIngredientsProperly()
        {
            // Arrange
            var salad = new Salad("Тестовый");
            salad.AddIngredient(new RootVegetable("Морковь", 150, 41, true));   // 61.5 ккал
            salad.AddIngredient(new LeafyVegetable("Огурец", 100, 15, true)); // 15.0 ккал
            salad.AddIngredient(new Dressing("Масло", 10, 884, 99.9));        // 88.4 ккал

            // Act
            double total = salad.CalculateTotalCalories();

            // Assert
            Assert.Equal(164.9, total, precision: 2);
        }

        [Fact]
        public void CalculateTotalWeight_ShouldReturnSumOfWeights()
        {
            // Arrange
            var salad = new Salad("Тестовый");
            salad.AddIngredient(new RootVegetable("Свекла", 200, 43, true));
            salad.AddIngredient(new LeafyVegetable("Томат", 120, 18, true));

            // Act
            double weight = salad.CalculateTotalWeight();

            // Assert
            Assert.Equal(320.0, weight, precision: 2);
        }

        [Fact]
        public void SortByCaloriesPer100g_ShouldOrderFromLowestToHighest()
        {
            // Arrange
            var salad = new Salad("Тестовый");
            var dressing = new Dressing("Соус", 20, 350, 35.0);
            var leafy = new LeafyVegetable("Салат", 80, 14, true);
            var root = new RootVegetable("Морковь", 100, 41, true);

            salad.AddIngredient(dressing);
            salad.AddIngredient(leafy);
            salad.AddIngredient(root);

            // Act
            salad.SortByCaloriesPer100g();

            // Assert
            Assert.Equal(new[] { "Салат", "Морковь", "Соус" }, salad.Ingredients.Select(i => i.Name).ToArray());
        }

        [Fact]
        public void FindByCalorieRange_ShouldReturnIngredientsInsideBounds()
        {
            // Arrange
            var salad = new Salad("Тестовый");
            salad.AddIngredient(new LeafyVegetable("Огурец", 100, 15, true));
            salad.AddIngredient(new RootVegetable("Морковь", 100, 41, true));
            salad.AddIngredient(new Dressing("Масло", 15, 884, 99.9));

            // Act
            var matches = salad.FindByCalorieRange(15, 50).ToList();

            // Assert
            Assert.Equal(2, matches.Count);
            Assert.Contains(matches, i => i.Name == "Огурец");
            Assert.Contains(matches, i => i.Name == "Морковь");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Ingredient_NonPositiveWeight_ShouldThrow(double weight)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new RootVegetable("Свекла", weight, 43, true));
        }

        [Fact]
        public void Ingredient_NegativeCalories_ShouldThrow()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new LeafyVegetable("Огурец", 100, -5, true));
        }

        [Fact]
        public void AddIngredient_Null_ShouldThrow()
        {
            var salad = new Salad("Тестовый");
            Assert.Throws<ArgumentNullException>(() => salad.AddIngredient(null!));
        }

        [Fact]
        public void SaladLoader_LoadFromFile_ShouldParseValidLinesAndSkipComments()
        {
            // Arrange
            string tempFile = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(tempFile, new[]
                {
                "# Комментарий",
                "",
                "Root|Морковь|100|41|true",
                "Leafy|Огурец|150|15|true",
                "Dressing|Масло|20|884|99.9"
            });

                // Act
                Salad salad = SaladLoader.LoadFromFile(tempFile, "Из файла");

                // Assert
                Assert.NotNull(salad);
                Assert.Equal(3, salad!.Ingredients.Count);
                Assert.Equal(16.5 + 41.0 + 176.8, salad.CalculateTotalCalories(), precision: 2);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }
    }
}