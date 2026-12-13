using System;

namespace CateringOrderManager
{
    class FoodItem
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public FoodItem(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Item: {Name} | Price: {Price} TK");
        }
    }
}