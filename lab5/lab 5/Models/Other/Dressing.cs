using ChefSaladApp.Models.Base;

namespace ChefSaladApp.Models.Other
{
    public class Dressing : Ingredient
    {
        public double FatPercentage { get; set; }

        public Dressing(string name, double weightGrams, double caloriesPer100g, double fatPercentage)
            : base(name, weightGrams, caloriesPer100g)
        {
            FatPercentage = fatPercentage;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | [Заправка, жирность: {FatPercentage}%]";
        }
    }
}