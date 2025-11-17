using MongoDB.Driver;
using ShopBot.Core.Settings;

namespace ShopBot.Infrastructure.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly MongoClient _mongoClient;

    public MongoDbContext(MongoDbSettings settings)
    {
        _mongoClient = new MongoClient(settings.ConnectionString);
        _database = _mongoClient.GetDatabase(settings.DatabaseName);
    }

    public IMongoCollection<T> GetCollection<T>(string name)
    {
        return _database.GetCollection<T>(name);
    }

    public IMongoDatabase Database => _database;
    public MongoClient Client => _mongoClient;
}
