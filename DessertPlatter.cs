using System;

namespace CateringOrderManager
{
    class DessertPlatter : Platter
    {
        public int DessertItems { get; set; }

        public DessertPlatter(string name, double price, int capacity, int dessertItems)
            : base(name, price, capacity)
        {
            DessertItems = dessertItems;
        }

        public override void Display()
        {
            Console.WriteLine($"Dessert Platter: {Name} | Desserts: {DessertItems} Types | Serves: {PersonCapacity} People | Price: {Price} TK");
        }
    }
}