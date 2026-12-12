public class Address
{
    private string _street; // This is an attribute that stores the street address of the event venue
    private string _city; // This is an attribute that stores the city of the event venue
    private string _state; // This is an attribute that stores the state or region of the event venue
    private string _country; // This is an attribute that stores the country of the event venue

    public Address(string street, string city, string state, string country) // This is a constructor that sets up the event location's address fields
    {
        _street = street; // This is a behavior that assigns the address fields from the constructor parameters
        _city = city;
        _state = state;
        _country = country;
    }

    public string GetFullAddress() // This is a method that returns the formatted multi-line venue address
    {
        return $"{_street}\n{_city}, {_state}\n{_country}"; // This is a behavior that formats and returns the street, city, state, and country
    }
}

