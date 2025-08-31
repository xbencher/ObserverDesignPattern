using ObserverDesignPattern.Core.NormalObserverPattern.Enum;
using ObserverDesignPattern.Core.NormalObserverPattern.Imp;

namespace ObserverDesignPattern.Core.NormalObserverPattern;

public interface IProduct
{
    void Attach(Customer customer);
    void Detach(Customer customer);
    void SetStockStatus(StockStatus status);
}