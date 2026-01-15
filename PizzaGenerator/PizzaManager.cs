using System;
using System.Collections.Generic;

namespace PizzaGenerator
{
    public class PizzaManager
    {
        private List<Ingredient> availableIngredients = new List<Ingredient>();
        private List<Pizza> predefinedPizzas = new List<Pizza>();
        private Order currentOrder;

        public PizzaManager()
        {
            InitializeIngredients();
            InitializePredefinedPizzas();
            currentOrder = new Order();
        }

        public void Run()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("      WELCOME TO PIZZA GENERATOR!       ");
            Console.WriteLine("========================================");
            Console.WriteLine("\nCreate your perfect pizza with our generator!");

            bool exit = false;

            while (!exit)
            {
                ShowMainMenu();

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SelectPredefinedPizza();
                        break;
                    case "2":
                        BuildCustomPizza();
                        break;
                    case "3":
                        SelectPredefinedWithExtras();
                        break;
                    case "4":
                        ViewCart();
                        break;
                    case "5":
                        Checkout();
                        break;
                    case "6":
                        ShowAvailableIngredients();
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("\nThank you for visiting! Goodbye!");
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice. Please try again.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private void InitializeIngredients()
        {
            availableIngredients.Add(new Ingredient("Mozzarella", 15));
            availableIngredients.Add(new Ingredient("Parmesan", 20));
            availableIngredients.Add(new Ingredient("Gouda", 18));
            availableIngredients.Add(new Ingredient("Pepperoni", 25));
            availableIngredients.Add(new Ingredient("Ham", 22));
            availableIngredients.Add(new Ingredient("Chicken", 20));
            availableIngredients.Add(new Ingredient("Salami", 23));
            availableIngredients.Add(new Ingredient("Bacon", 25));
            availableIngredients.Add(new Ingredient("Mushrooms", 15));
            availableIngredients.Add(new Ingredient("Chili Pepper", 10));
            availableIngredients.Add(new Ingredient("Tomatoes", 12));
            availableIngredients.Add(new Ingredient("Olives", 15));
            availableIngredients.Add(new Ingredient("Pineapple", 18));
            availableIngredients.Add(new Ingredient("Onion", 10));
            availableIngredients.Add(new Ingredient("Garlic", 8));
            availableIngredients.Add(new Ingredient("Basil", 7));
            availableIngredients.Add(new Ingredient("Oregano", 7));
            availableIngredients.Add(new Ingredient("BBQ Sauce", 12));
            availableIngredients.Add(new Ingredient("Hot Sauce", 10));
        }

        private void InitializePredefinedPizzas()
        {
            Pizza margherita = new Pizza("Margherita", 120);
            margherita.AddIngredient(availableIngredients[0]);
            margherita.AddIngredient(availableIngredients[10]);
            margherita.AddIngredient(availableIngredients[15]);
            predefinedPizzas.Add(margherita);

            Pizza pepperoni = new Pizza("Pepperoni", 150);
            pepperoni.AddIngredient(availableIngredients[3]);
            pepperoni.AddIngredient(availableIngredients[0]);
            pepperoni.AddIngredient(availableIngredients[10]);
            predefinedPizzas.Add(pepperoni);

            Pizza hawaiian = new Pizza("Hawaiian", 140);
            hawaiian.AddIngredient(availableIngredients[4]);
            hawaiian.AddIngredient(availableIngredients[12]);
            hawaiian.AddIngredient(availableIngredients[0]);
            predefinedPizzas.Add(hawaiian);

            Pizza meatLovers = new Pizza("Meat Lovers", 180);
            meatLovers.AddIngredient(availableIngredients[3]);
            meatLovers.AddIngredient(availableIngredients[4]);
            meatLovers.AddIngredient(availableIngredients[6]);
            meatLovers.AddIngredient(availableIngredients[7]);
            meatLovers.AddIngredient(availableIngredients[0]);
            predefinedPizzas.Add(meatLovers);

            Pizza vegetarian = new Pizza("Vegetarian", 130);
            vegetarian.AddIngredient(availableIngredients[8]);
            vegetarian.AddIngredient(availableIngredients[10]);
            vegetarian.AddIngredient(availableIngredients[11]);
            vegetarian.AddIngredient(availableIngredients[13]);
            vegetarian.AddIngredient(availableIngredients[0]);
            predefinedPizzas.Add(vegetarian);
        }

        private void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("              MAIN MENU                 ");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Select predefined pizza");
            Console.WriteLine("2. Build custom pizza");
            Console.WriteLine("3. Select predefined pizza with extras");
            Console.WriteLine("4. View cart");
            Console.WriteLine("5. Checkout");
            Console.WriteLine("6. Show available ingredients");
            Console.WriteLine("0. Exit");
            Console.WriteLine("========================================");
            Console.Write("Your choice: ");
        }

        private void SelectPredefinedPizza()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("        SELECT PREDEFINED PIZZA         ");
            Console.WriteLine("========================================");

            for (int i = 0; i < predefinedPizzas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {predefinedPizzas[i]}");
            }

            Console.WriteLine("0. Back to main menu");
            Console.WriteLine("========================================");
            Console.Write("Choose pizza: ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= predefinedPizzas.Count)
            {
                Pizza selectedPizza = predefinedPizzas[choice - 1];
                currentOrder.AddPizza(selectedPizza);
                Console.WriteLine($"\nPizza \"{selectedPizza.Name}\" added to cart!");
            }
            else if (choice == 0)
            {
                Console.WriteLine("\nReturning to main menu...");
            }
            else
            {
                Console.WriteLine("\nInvalid choice.");
            }
        }

        private void BuildCustomPizza()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("         BUILD CUSTOM PIZZA             ");
            Console.WriteLine("========================================");

            Console.Write("Enter pizza name: ");
            string pizzaName = Console.ReadLine();

            Console.Write("Enter base price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal basePrice))
            {
                Console.WriteLine("Invalid price format. Default price set: 100.");
                basePrice = 100;
            }

            Pizza customPizza = new Pizza(pizzaName, basePrice);

            bool addingIngredients = true;
            while (addingIngredients)
            {
                Console.Clear();
                Console.WriteLine($"Building pizza: {pizzaName}");
                Console.WriteLine("Available ingredients:");

                for (int i = 0; i < availableIngredients.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {availableIngredients[i]}");
                }

                Console.WriteLine("\n0. Finish adding ingredients");
                Console.WriteLine("========================================");
                Console.Write("Choose ingredient to add: ");

                if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= availableIngredients.Count)
                {
                    Ingredient selectedIngredient = availableIngredients[choice - 1];
                    customPizza.AddIngredient(selectedIngredient);
                    Console.WriteLine($"\nIngredient \"{selectedIngredient.Name}\" added!");
                }
                else if (choice == 0)
                {
                    addingIngredients = false;
                }
                else
                {
                    Console.WriteLine("\nInvalid choice.");
                }

                if (addingIngredients)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }

            currentOrder.AddPizza(customPizza);
            Console.WriteLine($"\nYour pizza \"{customPizza.Name}\" added to cart!");
            Console.WriteLine($"Total price: {customPizza.TotalPrice:C}");
        }

        private void SelectPredefinedWithExtras()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("   PREDEFINED PIZZA WITH EXTRAS         ");
            Console.WriteLine("========================================");

            for (int i = 0; i < predefinedPizzas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {predefinedPizzas[i].GetShortInfo()}");
            }

            Console.WriteLine("0. Back to main menu");
            Console.WriteLine("========================================");
            Console.Write("Choose pizza: ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= predefinedPizzas.Count)
            {
                Pizza selectedPizza = predefinedPizzas[choice - 1];
                Pizza pizzaWithExtras = selectedPizza.CloneWithNewName(selectedPizza.Name + " (with extras)");

                bool addingExtras = true;
                while (addingExtras)
                {
                    Console.Clear();
                    Console.WriteLine($"Adding extras to: {selectedPizza.Name}");
                    Console.WriteLine("Current ingredients:");
                    foreach (var ingredient in pizzaWithExtras.Ingredients)
                    {
                        Console.WriteLine($"  - {ingredient.Name}");
                    }

                    Console.WriteLine("\nAvailable extra ingredients:");
                    for (int i = 0; i < availableIngredients.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {availableIngredients[i]}");
                    }

                    Console.WriteLine("\n0. Finish adding extras");
                    Console.WriteLine("========================================");
                    Console.Write("Choose extra ingredient: ");

                    if (int.TryParse(Console.ReadLine(), out int extraChoice) && extraChoice > 0 && extraChoice <= availableIngredients.Count)
                    {
                        Ingredient extraIngredient = availableIngredients[extraChoice - 1];
                        pizzaWithExtras.AddIngredient(extraIngredient);
                        Console.WriteLine($"\nExtra ingredient \"{extraIngredient.Name}\" added!");
                    }
                    else if (extraChoice == 0)
                    {
                        addingExtras = false;
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid choice.");
                    }

                    if (addingExtras)
                    {
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                }

                currentOrder.AddPizza(pizzaWithExtras);
                Console.WriteLine($"\nPizza \"{pizzaWithExtras.Name}\" added to cart!");
            }
            else if (choice == 0)
            {
                Console.WriteLine("\nReturning to main menu...");
            }
            else
            {
                Console.WriteLine("\nInvalid choice.");
            }
        }

        private void ViewCart()
        {
            Console.Clear();
            currentOrder.PrintCart();
        }

        private void Checkout()
        {
            Console.Clear();

            if (currentOrder.Pizzas.Count == 0)
            {
                Console.WriteLine("Your cart is empty. Add pizzas before checkout.");
                return;
            }

            currentOrder.PrintCart();

            Console.Write("\nConfirm order? (Y/N): ");
            string confirm = Console.ReadLine().ToUpper();

            if (confirm == "Y" || confirm == "YES")
            {
                currentOrder.PrintReceipt();
                currentOrder = new Order();

                Console.WriteLine("\nPress any key to return to main menu...");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("\nOrder cancelled.");
            }
        }

        private void ShowAvailableIngredients()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("      AVAILABLE INGREDIENTS             ");
            Console.WriteLine("========================================");

            for (int i = 0; i < availableIngredients.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableIngredients[i]}");
            }

            Console.WriteLine("========================================");
        }
    }
}