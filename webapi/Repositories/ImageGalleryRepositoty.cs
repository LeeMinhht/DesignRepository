using webapi.Context;
using webapi.Models;

namespace webapi.Repositories
{
    public class ImageGalleryRepositoty: GenericRepository<ImageGallery>, IImageGalleryRepository
    {
        private readonly MyDBContext _dbContext;
        public ImageGalleryRepositoty(MyDBContext dbContext): base(dbContext) 
        {
            _dbContext = dbContext;
        }

    }
}
