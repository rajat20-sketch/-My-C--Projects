using System;

namespace CateringOrderManager
{
    class Dessert : FoodItem
    {
        public int SweetLevel { get; set; }

        public Dessert(string name, double price, int sweetLevel)
            : base(name, price)
        {
            SweetLevel = sweetLevel;
        }

        public override void Display()
        {
            Console.WriteLine($"Dessert: {Name} | Sweet Level: {SweetLevel}/10 | Price: {Price} TK ");
        }
    }
}