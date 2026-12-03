using ChefSaladApp.Models.Base;

namespace ChefSaladApp.Models.Vegetables
{
    public class RootVegetable : Ingredient
    {
        public bool NeedsPeeling { get; set; }

        public RootVegetable(string name, double weightGrams, double caloriesPer100g, bool needsPeeling)
            : base(name, weightGrams, caloriesPer100g)
        {
            NeedsPeeling = needsPeeling;
        }

        public override string ToString()
        {
            string peelInfo = NeedsPeeling ? "требует очистки" : "не требует очистки";
            return $"{base.ToString()} | [Корнеплод, {peelInfo}]";
        }
    }
}