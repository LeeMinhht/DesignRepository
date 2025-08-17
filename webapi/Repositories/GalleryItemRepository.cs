using webapi.Context;
using webapi.Models;

namespace webapi.Repositories
{
    public class GalleryItemRepository : GenericRepository<GalleryItem>, IGalleryItemRepository
    {
        private readonly MyDBContext _dbContext;
        public GalleryItemRepository(MyDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
