using System.Collections.Generic;
using System.Linq;

namespace PizzaGenerator
{
    public class Pizza
    {
        public string Name { get; set; }
        public List<Ingredient> Ingredients { get; set; }
        public decimal BasePrice { get; set; }

        public Pizza(string name, decimal basePrice)
        {
            Name = name;
            BasePrice = basePrice;
            Ingredients = new List<Ingredient>();
        }

        public decimal TotalPrice
        {
            get
            {
                decimal ingredientsPrice = Ingredients.Sum(i => i.Price);
                return BasePrice + ingredientsPrice;
            }
        }

        public void AddIngredient(Ingredient ingredient)
        {
            Ingredients.Add(ingredient);
        }

        public Pizza CloneWithNewName(string newName)
        {
            Pizza clone = new Pizza(newName, this.BasePrice);
            foreach (var ingredient in this.Ingredients)
            {
                clone.AddIngredient(ingredient);
            }
            return clone;
        }

        public override string ToString()
        {
            string ingredients = string.Join(", ", Ingredients.Select(i => i.Name));
            return $"{Name} - {TotalPrice:C}\n   Ingredients: {ingredients}";
        }

        public string GetShortInfo()
        {
            return $"{Name} - {TotalPrice:C}";
        }
    }
}