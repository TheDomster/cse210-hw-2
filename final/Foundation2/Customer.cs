class Customer
{
    private string _customerName; // This is an attribute that stores the customer's full name
    private Address _customerAddress; // This is an attribute that stores the customer's Address object

    public Customer(string customerName, Address customerAddress) // This is a constructor that initializes the customer's name and address
    {
        _customerName = customerName; // This is a behavior that assigns the customer name and address attributes
        _customerAddress = customerAddress;
    }

    public string GetCustomerName() // This is a method that returns the customer's name
    {
        return _customerName; // This is a behavior that retrieves and returns _customerName
    }

    public Address GetCustomerAddress() // This is a method that returns the customer's Address object
    {
        return _customerAddress; // This is a behavior that retrieves and returns _customerAddress
    }

    public bool IsInUSA() // This is a method that checks if the customer lives in the USA
    {
        return _customerAddress.IsInUSA(); // This is a behavior that asks the customer's Address object whether it is in the USA
    }
}

