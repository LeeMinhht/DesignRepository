using webapi.Context;
using webapi.Models;

namespace webapi.Repositories
{
    public class AnnouncementRepository : GenericRepository<Announcement>, IAnnouncementRepository
    {
        private readonly MyDBContext _dbContext;
        public AnnouncementRepository(MyDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
