using DLL.Documents;
using DLL.Mappers;
using Domain.Context;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zhereb2.Models;

namespace DLL.Repositories
{
    public class RefreshTokenRepository : Repository<RefreshTokenDocument, RefreshToken>
    {
        readonly IMongoCollection<RefreshTokenDocument> _collection;

        public RefreshTokenRepository(MongoDbContext context) : base(context, Mapper.ToDomain, Mapper.ToDocument)
        {
            _collection = context.GetCollection<RefreshTokenDocument>(typeof(RefreshTokenDocument).Name);
        }

        public async Task<RefreshToken?> GetRefreshAsync(string token)
        {
            var document = await _collection.Find(x => x.Token == token).FirstOrDefaultAsync();
            return document != null ? Mapper.ToDomain(document) : null;
        }

        public async Task RevokeAllAsync(string userId)
        {
            var filter = Builders<RefreshTokenDocument>.Filter.Eq(x => x.UserId, userId);
            var update = Builders<RefreshTokenDocument>.Update.Set(x => x.IsRevoked, true);
            await _collection.UpdateManyAsync(filter, update);
        }
    }
}
