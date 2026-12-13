using System;

namespace CateringOrderManager
{
    class Beverage : FoodItem
    {
        public string Size { get; set; }

        public Beverage(string name, double price, string size)
            : base(name, price)
        {
            Size = size;
        }

        public override void Display()
        {
            Console.WriteLine($"Beverage: {Name} | Size: {Size} | Price: {Price} TK ");
        }
    }
}