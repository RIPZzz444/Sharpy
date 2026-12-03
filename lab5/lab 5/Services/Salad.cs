using System;
using System.Collections.Generic;
using System.Linq;
using ChefSaladApp.Models.Base;

namespace ChefSaladApp.Services
{
    public class Salad
    {
        public string Name { get; set; }
        private readonly List<Ingredient> _ingredients = new List<Ingredient>();

        public IReadOnlyList<Ingredient> Ingredients => _ingredients.AsReadOnly();

        public Salad(string name)
        {
            Name = name;
        }

        public void AddIngredient(Ingredient ingredient)
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient));

            _ingredients.Add(ingredient);
        }

        public double CalculateTotalCalories()
        {
            return _ingredients.Sum(i => i.TotalCalories);
        }

        public double CalculateTotalWeight()
        {
            return _ingredients.Sum(i => i.WeightGrams);
        }

        public void SortByCaloriesPer100g()
        {
            _ingredients.Sort((x, y) => x.CaloriesPer100g.CompareTo(y.CaloriesPer100g));
        }

        public void SortByWeight()
        {
            _ingredients.Sort((x, y) => x.WeightGrams.CompareTo(y.WeightGrams));
        }

        public IEnumerable<Ingredient> FindByCalorieRange(double minCalories, double maxCalories)
        {
            return _ingredients.Where(i => i.CaloriesPer100g >= minCalories && i.CaloriesPer100g <= maxCalories);
        }

        public void PrintSaladInfo()
        {
            Console.WriteLine($"=== Салат: \"{Name}\" ===");
            Console.WriteLine($"Состав ({_ingredients.Count} ингр.):");
            foreach (var ing in _ingredients)
            {
                Console.WriteLine($"  • {ing}");
            }
            Console.WriteLine(new string('-', 70));
            Console.WriteLine($"Общий вес: {CalculateTotalWeight():F1} г | Итоговая калорийность: {CalculateTotalCalories():F1} ккал\n");
        }
    }
}