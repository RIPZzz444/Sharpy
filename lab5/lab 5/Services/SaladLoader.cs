using System;
using System.Globalization;
using System.IO;
using ChefSaladApp.Models.Base;
using ChefSaladApp.Models.Other;
using ChefSaladApp.Models.Vegetables;

namespace ChefSaladApp.Services
{
    public static class SaladLoader
    {
        public static Salad LoadFromFile(string filePath, string saladName)
        {
            var salad = new Salad(saladName);

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"[Внимание] Файл {filePath} не найден.");
                return null;
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                string[] parts = line.Split('|');
                if (parts.Length < 5) continue;

                string type = parts[0].Trim();
                string name = parts[1].Trim();
                double weight = ParseDouble(parts[2]);
                double calories = ParseDouble(parts[3]);

                Ingredient ingredient = type switch
                {
                    "Root" => new RootVegetable(name, weight, calories, bool.Parse(parts[4].Trim())),
                    "Leafy" => new LeafyVegetable(name, weight, calories, bool.Parse(parts[4].Trim())),
                    "Dressing" => new Dressing(name, weight, calories, ParseDouble(parts[4])),
                    _ => null
                };

                if (ingredient != null)
                {
                    salad.AddIngredient(ingredient);
                }
            }

            return salad;
        }

        private static double ParseDouble(string raw)
        {
            string normalized = raw.Trim().Replace(',', '.');
            return double.Parse(normalized, CultureInfo.InvariantCulture);
        }
    }
}
