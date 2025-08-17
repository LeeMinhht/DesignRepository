using webapi.Context;
using webapi.Models;

namespace webapi.Repositories
{
    public class HowDoIRepository : GenericRepository<HowDoI>, IHowDoIRepository
    {
        private readonly MyDBContext _dbContext;
        public HowDoIRepository(MyDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
