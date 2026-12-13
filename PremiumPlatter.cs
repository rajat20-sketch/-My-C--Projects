using System;

namespace CateringOrderManager
{
    class PremiumPlatter : Platter
    {
        public string BonusItem { get; set; }

        public PremiumPlatter(string name, double price, int capacity, string bonus)
            : base(name, price, capacity)
        {
            BonusItem = bonus;
        }

        public override void Display()
        {
            Console.WriteLine($"Premium Platter: {Name} | Serves: {PersonCapacity} People | Bonus: {BonusItem} | Price: {Price} TK ");
        }
    }
}