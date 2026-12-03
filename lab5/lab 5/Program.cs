using ChefSaladApp.Services;
using System;
using System.Reflection;

namespace ChefSaladApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("        ПРОЕКТ PRODUCT BUILDER: ШЕФ-ПОВАР (САЛАТ)                    ");
            string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "ingredients.txt");
            var salad = SaladLoader.LoadFromFile(dataPath, "Витаминный");

            if (salad == null || salad.Ingredients.Count == 0)
            {
                salad = new Services.Salad("Витаминный (Ручная сборка)");
                salad.AddIngredient(new Models.Vegetables.RootVegetable("Морковь", 150, 41, true));
                salad.AddIngredient(new Models.Vegetables.LeafyVegetable("Огурец свежий", 120, 15, true));
                salad.AddIngredient(new Models.Vegetables.LeafyVegetable("Помидор", 180, 18, true));
                salad.AddIngredient(new Models.Other.Dressing("Оливковое масло", 25, 884, 99.9));
            }

            salad.PrintSaladInfo();

            Console.WriteLine(">>> 1. Сортировка ингредиентов по калорийности (100г, по возрастанию):");
            salad.SortByCaloriesPer100g();
            salad.PrintSaladInfo();

            double minCal = 15;
            double maxCal = 50;
            Console.WriteLine($">>> 2. Поиск ингредиентов с калорийностью на 100г от {minCal} до {maxCal} ккал:");
            var found = salad.FindByCalorieRange(minCal, maxCal);
            foreach (var item in found)
            {
                Console.WriteLine($"  [Найден]: {item.Name} ({item.CaloriesPer100g} ккал / 100г)");
            }

            Console.WriteLine("\nСборка и анализ салата успешно завершены.");
        }
    }
}