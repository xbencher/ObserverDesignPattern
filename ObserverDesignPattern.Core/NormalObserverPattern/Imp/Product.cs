using ObserverDesignPattern.Core.NormalObserverPattern.Enum;

namespace ObserverDesignPattern.Core.NormalObserverPattern.Imp;

public class Product : IProduct
{
    public List<Customer> Customers { get; set; }
    public string ProductName { get; set; }
    public bool InStock { get; set; }
    public int Quantity { get; set; }

    public Product(string productName, int quantity)
    {
        ProductName = productName;
        InStock = false;
        Quantity = quantity;
        Customers = [];
    }
    
    public void Attach(Customer customer)
    {
        Customers.Add(customer);
    }

    public void Detach(Customer customer)
    {
        Customers.Remove(customer);
    }

    public void SetStockStatus(StockStatus status)
    {
        if (status == StockStatus.InStock)
        {
            InStock = true;
            foreach (Customer customer in Customers)
            {
                customer.Update(productName: ProductName);
            }
        }

    }
}