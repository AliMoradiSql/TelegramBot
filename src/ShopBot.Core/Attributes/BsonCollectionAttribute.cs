namespace ShopBot.Core.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class BsonCollectionAttribute : Attribute
{
    public string CollectionName { get; }

    public BsonCollectionAttribute(string collectionName)
    {
        CollectionName = collectionName;
    }
}
