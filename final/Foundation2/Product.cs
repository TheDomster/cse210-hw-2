class Product
{
    private string _title;
    private string _id;
    private double _unitPrice;
    private int _quantity;

    public Product(string title, string id, double unitPrice, int quantity) 
    {
        _title = title;
        _id = id;
        _unitPrice = unitPrice;
        _quantity = quantity;
    }

    public string GetTitle()
    {
        return _title;
    }

    public string GetId()
    {
        return _id;
    }

    public double GetTotalPrice()
    {
        return _unitPrice * _quantity;
    }
}

