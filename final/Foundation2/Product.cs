class Product
{
    private string _title; // This is an attribute that stores the name of the product
    private string _id; // This is an attribute that stores the product's unique ID
    private double _unitPrice; // This is an attribute that stores the price of a single unit of the product
    private int _quantity; // This is an attribute that stores how many units of the product were ordered

    public Product(string title, string id, double unitPrice, int quantity) // This is a constructor that initializes the product's title, ID, unit price, and quantity
    {
        _title = title; // This is a behavior that assigns the product attributes from the constructor parameters
        _id = id;
        _unitPrice = unitPrice;
        _quantity = quantity;
    }

    public string GetTitle() // This is a method that returns the product's name
    {
        return _title; // This is a behavior that retrieves and returns _title
    }

    public string GetId() // This is a method that returns the product's ID
    {
        return _id; // This is a behavior that retrieves and returns _id
    }

    public double GetTotalPrice() // This is a method that computes the total cost for this product line item
    {
        return _unitPrice * _quantity; // This is a behavior that multiplies unit price by quantity and returns the result
    }
}

