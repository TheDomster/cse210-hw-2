class Order
{
    private List<Product> _items = new List<Product>();
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddItem(Product item)
    {
        _items.Add(item);
    }

    public double GetShippingFee()
    {
        if (_customer.IsInUSA())
        {
            return 5;
        }
        else
        {
            return 35;
        }
    }

    public double GetTotalPrice()
    {
        double totalPrice = 0;
        foreach (Product item in _items)
        {
            totalPrice += item.GetTotalPrice();
        }
        totalPrice += GetShippingFee();
        return totalPrice;
    }

    public string CreatePackingLabel()
    {
        string label = "Packing Label:";
        foreach (Product item in _items)
        {
            label += $"\n{item.GetTitle()} (ID: {item.GetId()})";
        }
        return label;
    }

    public string CreateShippingLabel()
    {
        return $"Shipping Label:\n{_customer.GetCustomerName()}\n{_customer.GetCustomerAddress().GetFullAddress()}";
    }
}

