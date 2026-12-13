using System;
using System.Collections.Generic;

namespace CateringOrderManager
{
    class Program
    { 
        static void Main(string[] args)
        { while(true)
          {
            try
            {
                Console.WriteLine("===== Catering Order Manager =====");

                Console.Write("Enter Customer Name: ");
                string name = Console.ReadLine();

                foreach (char c in name)
                {
                    if (!char.IsLetter(c) && c != ' ')
                        throw new InvalidNameException();
                }

                Console.Write("Enter Phone Number: ");
                string phone = Console.ReadLine();

                if (phone.Length != 11 || !long.TryParse(phone, out _))
                    throw new InvalidPhoneNumberException();

                Customer customer = new Customer(name, phone);

                List<FoodItem> menu = new List<FoodItem>()
                {
                    
                    new FoodItem("Chicken Biriyani", 220),
                    new FoodItem("Mutton Tehari", 280),
                    new FoodItem("Chicken Roast", 120),
                    new FoodItem("Fish Fry", 180),
                    new FoodItem("Thai Soup", 150),
                    new FoodItem("Naan & Grill", 260),
                    new FoodItem("Burger Meal", 300),
                    new FoodItem("Pasta Alfredo", 240),

                    
                    new Beverage("Coca Cola", 40, "250ml"),
                    new Beverage("Fresh Orange Juice", 120, "300ml"),
                    new Beverage("Cold Coffee", 180, "Large"),
                    new Beverage("Mango Smoothie", 200, "Large"),
                    new Beverage("Mineral Water", 25, "500ml"),
                      
                    new Dessert("Chocolate Cake", 150, 9),
                    new Dessert("Vanilla Ice Cream", 90, 7),
                    new Dessert("Brownie", 120, 8),
                    new Dessert("Cheese Cake", 180, 8),
                    new Dessert("Faluda", 140, 7),

                    
                    new Platter("Family BBQ Platter", 1800, 5),
                    new Platter("Wedding Special Platter", 4500, 12),
                    new Platter("Corporate Lunch Platter", 3000, 8),
                    new Platter("Seafood Deluxe Platter", 5200, 10),
                    new Platter("Mixed Grill Party Platter", 4000, 9),
                    new Platter("Student Combo Platter", 1500, 4),
                    new Platter("Birthday Party Platter", 3500, 7),

                    
                    new PremiumPlatter("Royal Mughlai Platter", 7000, 15, "Free Soft Drinks"),
                    new PremiumPlatter("Luxury Wedding Package", 12000, 25, "Free Dessert Table"),
                    new PremiumPlatter("Executive Buffet Platter", 8500, 18, "Premium Soup"),

                    
                    new DessertPlatter("Sweet Lovers Platter", 2200, 6, 5),
                    new DessertPlatter("Ice Cream Fiesta", 3000, 8, 7),
                    new DessertPlatter("Chocolate Heaven", 3500, 10, 9)
                };

                Console.WriteLine("========= MENU =========");

                for (int i = 0; i < menu.Count; i++)
                {
                    Console.Write($"{i + 1}. ");
                    menu[i].Display();
                }

                Order order = new Order();

                while (true)
                {
                    Console.Write("Select Item Number (0 to Finish): ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    if (choice == 0)
                        break;

                    if (choice < 1 || choice > menu.Count)
                    {
                        Console.WriteLine("Invalid item selection!");
                        continue;
                    }

                    Console.Write("Enter Quantity: ");
                    int qty = Convert.ToInt32(Console.ReadLine());

                    if (qty <= 0)
                    {
                        Console.WriteLine("Quantity must be positive!");
                        continue;
                    }

                    order.AddItem(menu[choice - 1], qty);

                    Console.WriteLine("Item Added Successfully!");

                    Console.Write("Do you want to order more? (yes/no): ");
                    string more = Console.ReadLine().ToLower();

                    if (more != "yes" && more != "no")
                        throw new InvalidYesNoException();

                    if (more != "yes")
                    {
                        break;
                    }
                }

                customer.DisplayCustomer();
                order.ShowBill();

                Console.WriteLine("Thank You For Ordering From Our Catering Service!");
            }

            catch (InvalidNameException ex)
            {
                Console.WriteLine("Name Error: " + ex.Message);
            }
            catch (InvalidPhoneNumberException ex)
            {
                Console.WriteLine("Phone Error: " + ex.Message);
            }
            catch (InvalidYesNoException ex)
            {
                Console.WriteLine("Input Error: " + ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Input must be numeric where required!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        }
    }
}
