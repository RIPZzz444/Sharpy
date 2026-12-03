using ChefSaladApp.Models.Base;

namespace ChefSaladApp.Models.Vegetables
{
    public class LeafyVegetable : Ingredient
    {
        public bool IsFresh { get; set; }

        public LeafyVegetable(string name, double weightGrams, double caloriesPer100g, bool isFresh)
            : base(name, weightGrams, caloriesPer100g)
        {
            IsFresh = isFresh;
        }

        public override string ToString()
        {
            string freshInfo = IsFresh ? "свежий" : "консервированный/замороженный";
            return $"{base.ToString()} | [Листовой, {freshInfo}]";
        }
    }
}