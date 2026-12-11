using MongoDB.Driver;
namespace Subsystem1.Data;

public static class Db
{
    public static IMongoDatabase Database { get; private set; } = null!;
    public static void Init(string connectionString) =>
        Database = new MongoClient(connectionString).GetDatabase("Sia_set1_db");
}
