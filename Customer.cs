using System;

namespace CateringOrderManager
{
    class Customer
    {
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }

        public Customer(string name, string phone)
        {
            CustomerName = name;
            PhoneNumber = phone;
        }

        public void DisplayCustomer()
        {
            Console.WriteLine("Customer Information \n");
            Console.WriteLine("---------------------");
            Console.WriteLine("Name : " + CustomerName);
            Console.WriteLine("Phone: " + PhoneNumber);
        }
    }
}