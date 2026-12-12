// Student: Dominic Emilio Clemence
// Class: CSE210 Section A3
// Assignment: Final - Foundation 2 - Online Ordering - Encapsulation

using System;

class Program
{
    static void Main(string[] args) // This is a method that serves as the entry point to build sample orders and display their labels and totals
    {
        List<Order> shopOrders = new List<Order>(); // This is a behavior that creates a list to store all Order objects

        Address caAddress = new Address("418 Ocean Ave", "Santa Monica", "CA", "USA"); // This is a behavior that creates the USA customer, their address, their order, and their products
        Customer camilo = new Customer("Camilo Cuartas", caAddress);
        Order camiloOrder = new Order(camilo);
        Product item1 = new Product("Acoustic Guitar Strings", "GTR-104", 12.99, 3);
        Product item2 = new Product("Trigger Capo", "GTR-215", 19.50, 1);
        Product item3 = new Product("Padded Leather Guitar Strap", "GTR-308", 34.00, 1);
        camiloOrder.AddItem(item1); // This is a behavior that adds the three products to Camilo's order
        camiloOrder.AddItem(item2);
        camiloOrder.AddItem(item3);

        Address colombiaAddress = new Address("Carrera 43A #14-109", "Medellin", "Antioquia", "Colombia"); // This is a behavior that creates the international customer, their address, their order, and their products
        Customer gilma = new Customer("Gilma Villegas", colombiaAddress);
        Order gilmaOrder = new Order(gilma);
        Product item4 = new Product("Clip-On Chromatic Tuner", "GTR-412", 24.99, 2);
        Product item5 = new Product("Overdrive Effects Pedal", "GTR-519", 89.00, 1);
        Product item6 = new Product("10ft Braided Instrument Cable", "GTR-603", 18.50, 2);
        gilmaOrder.AddItem(item4); // This is a behavior that adds the three products to Gilma's order
        gilmaOrder.AddItem(item5);
        gilmaOrder.AddItem(item6);

        shopOrders.Add(camiloOrder); // This is a behavior that adds both orders to the shopOrders list
        shopOrders.Add(gilmaOrder);

        foreach (Order currentOrder in shopOrders) // This is a behavior that loops through each order and prints its packing label, shipping label, and total price
        {
            Console.WriteLine(currentOrder.CreatePackingLabel());
            Console.WriteLine();
            Console.WriteLine(currentOrder.CreateShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Price: ${currentOrder.GetTotalPrice()}");
            Console.WriteLine();
        }

    }
}