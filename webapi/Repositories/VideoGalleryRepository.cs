using webapi.Context;
using webapi.Models;

namespace webapi.Repositories
{
    public class VideoGalleryRepository : GenericRepository<VideoGallery>, IVideoGalleryRepository
    {
        private readonly MyDBContext _dbContext;
        public VideoGalleryRepository(MyDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
