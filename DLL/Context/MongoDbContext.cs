using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Context
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _db;

        public MongoDbContext()
        {
            var connectionString = "mongodb+srv://sebalebid3_db_user:G0oTm5QY4pvLKmSo@petdb.85c3gq7.mongodb.net/"; 
            var client = new MongoClient(connectionString);
            _db = client.GetDatabase("PetDB");
        }

        public IMongoCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);
    }
}
