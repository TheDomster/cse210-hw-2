class Address
{
    private string _street; // This is an attribute that stores the street address
    private string _city; // This is an attribute that stores the city name
    private string _state; // This is an attribute that stores the state or province name
    private string _country; // This is an attribute that stores the country name

    public Address(string street, string city, string state, string country) // This is a constructor that sets up the address details
    {
        _street = street; // This is a behavior that assigns the address fields from the constructor parameters
        _city = city;
        _state = state;
        _country = country;
    }

    public bool IsInUSA() // This is a method that checks whether the address is located in the USA
    {
        if (_country == "USA" || _country == "usa" || _country == "Usa") // This is a behavior that returns true if the country is USA and false otherwise
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public string GetFullAddress() // This is a method that returns the formatted multi-line address string
    {
        return $"{_street}\n{_city}, {_state}\n{_country}"; // This is a behavior that combines the street, city, state, and country into one formatted string
    }
}


