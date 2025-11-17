using MongoDB.Driver;
using ShopBot.Core.Entities;
using ShopBot.Core.Interfaces;
using ShopBot.Infrastructure.Data;

namespace ShopBot.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly MongoDbContext _context;
    private readonly IClientSessionHandle? _session;
    private IRepository<User>? _users;
    private IRepository<Product>? _products;
    private IRepository<Category>? _categories;
    private IRepository<Cart>? _carts;
    private IRepository<Order>? _orders;

    public UnitOfWork(MongoDbContext context)
    {
        _context = context;
    }

    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<Product> Products => _products ??= new Repository<Product>(_context);
    public IRepository<Category> Categories => _categories ??= new Repository<Category>(_context);
    public IRepository<Cart> Carts => _carts ??= new Repository<Cart>(_context);
    public IRepository<Order> Orders => _orders ??= new Repository<Order>(_context);

    public async Task StartTransactionAsync()
    {
        if (_session == null)
        {
            var session = await _context.Client.StartSessionAsync();
            session.StartTransaction();
        }
    }

    public async Task CommitTransactionAsync()
    {
        if (_session != null)
        {
            await _session.CommitTransactionAsync();
        }
    }

    public async Task AbortTransactionAsync()
    {
        if (_session != null)
        {
            await _session.AbortTransactionAsync();
        }
    }

    public void Dispose()
    {
        _session?.Dispose();
    }
}
