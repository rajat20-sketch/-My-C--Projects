using System;
using System.Collections.Generic;

namespace CateringOrderManager
{
    class Order
    {
        private List<FoodItem> orderedItems = new List<FoodItem>();
        private List<int> quantities = new List<int>();

        public void AddItem(FoodItem item, int quantity)
        {
            orderedItems.Add(item);
            quantities.Add(quantity);
        }

        public void ShowBill()
        {
            double total = 0;

            Console.WriteLine("========= ORDER SUMMARY =========");

            for (int i = 0; i < orderedItems.Count; i++)
            {
                double subTotal = orderedItems[i].Price * quantities[i];

                Console.WriteLine($"{orderedItems[i].Name} x {quantities[i]} = {subTotal} TK");

                total += subTotal;
            }

            Console.WriteLine("---------------------------------");
            Console.WriteLine($"Total Bill = {total} TK");
            Console.WriteLine("=================================");
        }
    }
}