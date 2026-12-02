using DLL.Interfaces;
using Domain.Context;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DLL.Repositories
{
    public class Repository<Document, Model> : IRepository<Document, Model> where Document : class where Model : class
    {
        MongoDbContext _context;
        IMongoCollection<Document> _collection;
        readonly Func<Document, Model> _toDomain;
        readonly Func<Model, Document> _toDocument;
        public Repository(MongoDbContext context, Func<Document, Model> toDomain, Func<Model, Document> toDocument)
        {
            _context = context;
            _collection = _context.GetCollection<Document>(typeof(Document).Name);
            _toDomain = toDomain;
            _toDocument = toDocument;
        }

        static FilterDefinition<Document>? BuildIdFilter(string id)
        {
            if (!ObjectId.TryParse(id, out var objectId)) return null;
            return Builders<Document>.Filter.Eq("_id", objectId);
        }

        public async Task<List<Model>> GetAllAsync()
        {
            var documents = await _collection.Find(_ => true).ToListAsync();
            return documents.Select(_toDomain).ToList();
        }
        public async Task<Model?> GetByIdAsync(string id)
        {
            var filter = BuildIdFilter(id);
            if (filter == null) return null;

            var document = await _collection.Find(filter).FirstOrDefaultAsync();
            return document != null ? _toDomain(document) : null;
        } 
        public async Task<Model> CreateAsync(Model entity)
        {
            var document = _toDocument(entity);
            await _collection.InsertOneAsync(document);
            return entity;
        }
        public async Task<Model?> UpdateAsync(Model entity, string id)
        {
            var filter = BuildIdFilter(id);
            if (filter == null) return null;

            var document = _toDocument(entity);
            var result = await _collection.ReplaceOneAsync(filter, document);
            return result.MatchedCount > 0 ? entity : null;
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var filter = BuildIdFilter(id);
            if (filter == null) return false;

            var result = await _collection.DeleteOneAsync(filter);
            return result.DeletedCount > 0;
        }
    }
}
