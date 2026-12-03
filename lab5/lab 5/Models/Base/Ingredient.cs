using System;

namespace ChefSaladApp.Models.Base
{
    public abstract class Ingredient
    {
        public string Name { get; set; }
        public double WeightGrams { get; set; }
        public double CaloriesPer100g { get; set; }

        protected Ingredient(string name, double weightGrams, double caloriesPer100g)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название ингредиента не может быть пустым.", nameof(name));

            if (weightGrams <= 0)
                throw new ArgumentOutOfRangeException(nameof(weightGrams), "Вес должен быть больше нуля.");

            if (caloriesPer100g < 0)
                throw new ArgumentOutOfRangeException(nameof(caloriesPer100g), "Калорийность не может быть отрицательной.");

            Name = name;
            WeightGrams = weightGrams;
            CaloriesPer100g = caloriesPer100g;
        }

        public double TotalCalories => (WeightGrams / 100.0) * CaloriesPer100g;

        public override string ToString()
        {
            return $"{Name,-20} | Вес: {WeightGrams,6:F1} г | Калорийность (100г): {CaloriesPer100g,5:F1} ккал | Итого: {TotalCalories,6:F1} ккал";
        }
    }
}