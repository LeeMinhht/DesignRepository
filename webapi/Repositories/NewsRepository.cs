using webapi.Context;
using webapi.Models;

namespace webapi.Repositories
{
    public class NewsRepository : GenericRepository<New>, INewRepository
    {
        private readonly MyDBContext _dbContext;
        public NewsRepository(MyDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
