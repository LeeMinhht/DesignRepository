using AutoMapper;
using webapi.Context;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;
using webapi.Repositories;

namespace webapi.Service
{
    public class DocumentGalleryService : CrudAppService<
        DocumentGallery, DocumentGalleryDto, DocumentGalletyDtoFile, int>, IDocumentGalleryService
    {
        private readonly IDocumentGalleryRepository _repository;
        private readonly IMapper _mapper;

        public DocumentGalleryService(IDocumentGalleryRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
    }
}
