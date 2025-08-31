namespace ObserverDesignPattern.Core.NormalObserverPattern.Imp;

public class Customer : ICustomer
{
    private string Name { get; set; }

    public Customer(string name)
    {
        Name = name;
    }
    public void Update(string productName)
    {
        Console.WriteLine($"Hey {Name}, {productName} is in stock");
    }
}