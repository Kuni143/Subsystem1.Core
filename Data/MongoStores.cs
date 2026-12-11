using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using MongoDB.Bson;
using MongoDB.Driver;
namespace Subsystem1.Data;

// Keeps sessions in Atlas so they survive container restarts.
public class MongoSessionCache : IDistributedCache
{
    static IMongoCollection<BsonDocument> C => Db.Database.GetCollection<BsonDocument>("web_sessions");
    static FilterDefinition<BsonDocument> Id(string k) => Builders<BsonDocument>.Filter.Eq("_id", k);

    public byte[]? Get(string key)
    {
        var d = C.Find(Id(key)).FirstOrDefault();
        if (d == null || d["expires"].ToUniversalTime() < DateTime.UtcNow) return null;
        return d["value"].AsByteArray;
    }
    public void Set(string key, byte[] value, DistributedCacheEntryOptions o) =>
        C.ReplaceOne(Id(key), new BsonDocument {
            { "_id", key }, { "value", value },
            { "ttl", (o.SlidingExpiration ?? TimeSpan.FromMinutes(20)).TotalSeconds },
            { "expires", DateTime.UtcNow + (o.SlidingExpiration ?? TimeSpan.FromMinutes(20)) }
        }, new ReplaceOptions { IsUpsert = true });
    public void Refresh(string key)
    {
        var d = C.Find(Id(key)).FirstOrDefault();
        if (d != null && d["expires"].ToUniversalTime() > DateTime.UtcNow)
            C.UpdateOne(Id(key), Builders<BsonDocument>.Update.Set("expires", DateTime.UtcNow.AddSeconds(d["ttl"].ToDouble())));
    }
    public void Remove(string key) => C.DeleteOne(Id(key));
    public Task<byte[]?> GetAsync(string k, CancellationToken t = default) => Task.FromResult(Get(k));
    public Task SetAsync(string k, byte[] v, DistributedCacheEntryOptions o, CancellationToken t = default) { Set(k, v, o); return Task.CompletedTask; }
    public Task RefreshAsync(string k, CancellationToken t = default) { Refresh(k); return Task.CompletedTask; }
    public Task RemoveAsync(string k, CancellationToken t = default) { Remove(k); return Task.CompletedTask; }
}

// Keeps cookie encryption keys in Atlas so every instance can read the same cookies.
public class MongoKeyRepository : IXmlRepository
{
    static IMongoCollection<BsonDocument> C => Db.Database.GetCollection<BsonDocument>("web_keys");
    public IReadOnlyCollection<XElement> GetAllElements() =>
        C.Find(new BsonDocument()).ToList().Select(d => XElement.Parse(d["xml"].AsString)).ToList();
    public void StoreElement(XElement element, string friendlyName) =>
        C.InsertOne(new BsonDocument("xml", element.ToString()));
}
