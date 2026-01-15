using System;
using System.Collections.Generic;
using System.Linq;

namespace PizzaGenerator
{
    public class Order
    {
        public List<Pizza> Pizzas { get; set; }
        public DateTime OrderTime { get; set; }
        public int OrderNumber { get; set; }

        private static int orderCounter = 1;

        public Order()
        {
            Pizzas = new List<Pizza>();
            OrderTime = DateTime.Now;
            OrderNumber = orderCounter++;
        }

        public void AddPizza(Pizza pizza)
        {
            Pizzas.Add(pizza);
        }

        public decimal TotalAmount
        {
            get
            {
                return Pizzas.Sum(p => p.TotalPrice);
            }
        }

        public void PrintReceipt()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("               ORDER RECEIPT            ");
            Console.WriteLine("========================================");
            Console.WriteLine($"Order Number: #{OrderNumber:D4}");
            Console.WriteLine($"Time: {OrderTime:dd.MM.yyyy HH:mm:ss}");
            Console.WriteLine("----------------------------------------");

            int itemNumber = 1;
            foreach (var pizza in Pizzas)
            {
                Console.WriteLine($"{itemNumber}. {pizza.Name}");
                Console.WriteLine($"   Base Price: {pizza.BasePrice:C}");

                if (pizza.Ingredients.Any())
                {
                    Console.WriteLine("   Additional Ingredients:");
                    foreach (var ingredient in pizza.Ingredients)
                    {
                        Console.WriteLine($"     - {ingredient.Name}: {ingredient.Price:C}");
                    }
                }

                Console.WriteLine($"   Total: {pizza.TotalPrice:C}");
                Console.WriteLine();
                itemNumber++;
            }

            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"TOTAL AMOUNT: {TotalAmount:C}");
            Console.WriteLine("========================================");
            Console.WriteLine("\nThank you for your order!");
            Console.WriteLine("Enjoy your meal! We hope to see you again!");
        }

        public void PrintCart()
        {
            Console.WriteLine("\n=== YOUR CART ===");

            if (!Pizzas.Any())
            {
                Console.WriteLine("Your cart is empty.");
                return;
            }

            int itemNumber = 1;
            foreach (var pizza in Pizzas)
            {
                Console.WriteLine($"{itemNumber}. {pizza}");
                itemNumber++;
            }

            Console.WriteLine($"\nTotal: {TotalAmount:C}");
            Console.WriteLine("=================");
        }
    }
}