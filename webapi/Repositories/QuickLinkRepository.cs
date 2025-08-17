using webapi.Context;
using webapi.Models;

namespace webapi.Repositories
{
    public class QuickLinkRepository : GenericRepository<QuickLinks>, IQuickLinkRepository
    {
        private readonly MyDBContext _dbContext;
        public QuickLinkRepository(MyDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
