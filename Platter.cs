using System;

namespace CateringOrderManager
{
    class Platter : FoodItem
    {
        public int PersonCapacity { get; set; }

        public Platter(string name, double price, int capacity)
            : base(name, price)
        {
            PersonCapacity = capacity;
        }

        public override void Display()
        {
            Console.WriteLine($"Platter: {Name} | Serves: {PersonCapacity} People | Price: {Price} TK ");
        }
    }
}