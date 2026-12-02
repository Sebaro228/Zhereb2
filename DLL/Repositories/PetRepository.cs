using DLL.Documents;
using DLL.Mappers;
using Domain.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zhereb2.Models;

namespace DLL.Repositories
{
    public class PetRepository : Repository<PetDocument, Pet>
    {
        public PetRepository(MongoDbContext context) : base(context, Mapper.ToDomain, Mapper.ToDocument)
        {
        }
    }
}
