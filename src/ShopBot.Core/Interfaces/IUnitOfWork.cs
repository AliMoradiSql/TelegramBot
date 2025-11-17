using ShopBot.Core.Entities;

namespace ShopBot.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Product> Products { get; }
    IRepository<Category> Categories { get; }
    IRepository<Cart> Carts { get; }
    IRepository<Order> Orders { get; }
    
    Task StartTransactionAsync();
    Task CommitTransactionAsync();
    Task AbortTransactionAsync();
}
