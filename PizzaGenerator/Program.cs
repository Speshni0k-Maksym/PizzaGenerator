using System;
using System.Collections.Generic;

namespace PizzaGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            PizzaManager manager = new PizzaManager();
            manager.Run();
        }
    }
}