class Order
{
    private List<Product> _items = new List<Product>(); // This is an attribute that stores the list of products in the order
    private Customer _customer; // This is an attribute that stores the Customer who placed the order

    public Order(Customer customer) // This is a constructor that creates an order for a specific customer
    {
        _customer = customer; // This is a behavior that assigns the customer attribute
    }

    public void AddItem(Product item) // This is a method that adds a product to the order
    {
        _items.Add(item); // This is a behavior that appends the given Product to the _items list
    }

    public double GetShippingFee() // This is a method that determines the shipping cost based on the customer's country
    {
        if (_customer.IsInUSA()) // This is a behavior that returns $5 for USA addresses and $35 for international addresses
        {
            return 5;
        }
        else
        {
            return 35;
        }
    }

    public double GetTotalPrice() // This is a method that calculates the total cost of the order including shipping
    {
        double totalPrice = 0; // This is a behavior that initializes the running total
        foreach (Product item in _items) // This is a behavior that loops through every product and adds its subtotal to totalPrice
        {
            totalPrice += item.GetTotalPrice();
        }
        totalPrice += GetShippingFee(); // This is a behavior that adds the shipping fee and returns the final order total
        return totalPrice;
    }

    public string CreatePackingLabel() // This is a method that builds the packing label listing all product names and IDs
    {
        string label = "Packing Label:"; // This is a behavior that starts the packing label text
        foreach (Product item in _items) // This is a behavior that loops through each product and appends its title and ID to the label
        {
            label += $"\n{item.GetTitle()} (ID: {item.GetId()})";
        }
        return label; // This is a behavior that returns the completed packing label
    }

    public string CreateShippingLabel() // This is a method that builds the shipping label with the customer's name and full address
    {
        return $"Shipping Label:\n{_customer.GetCustomerName()}\n{_customer.GetCustomerAddress().GetFullAddress()}"; // This is a behavior that formats and returns the customer's name and full address
    }
}

