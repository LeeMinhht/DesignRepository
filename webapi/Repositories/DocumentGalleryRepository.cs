using webapi.Context;
using webapi.Models;

namespace webapi.Repositories
{
    public class DocumentGalleryRepository : GenericRepository<DocumentGallery>, IDocumentGalleryRepository
    {
        private readonly MyDBContext _dbContext;
        public DocumentGalleryRepository(MyDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
