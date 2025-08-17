using AutoMapper;
using webapi.Dto;
using webapi.Dto.DtoFile;
using webapi.Models;

namespace webapi.Utills
{
    public class ApplicationMapper : Profile
    {
       public ApplicationMapper() { 
            CreateMap<Announcement, AnnouncementDto>().ReverseMap();
            CreateMap<AnnouncementDtoFile, Announcement>().ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image.SaveFilePathToFolder()));


            CreateMap<New, NewDto>().ReverseMap();
            CreateMap<NewsDtoFile, New>().ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image.SaveFilePathToFolder()));

            CreateMap<ImageGallery, ImageGalleryDto>().ReverseMap();
            CreateMap<ImageGalleryDtoFile, ImageGallery>().ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image.SaveFilePathToFolder()));

            CreateMap<VideoGallery, VideoGalleryDto>().ReverseMap();
            CreateMap<VideoDtoFile, VideoGallery>().ForMember(dest => dest.Video, opt => opt.MapFrom(src => src.Video.SaveFilePathToFolder()));

            CreateMap<DocumentGallery, DocumentGalleryDto>().ReverseMap();
            

            CreateMap<GalleryItem, GalleryItemDto>().ReverseMap();
            CreateMap<GalleryItemDtoFile, GalleryItem>().ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image.SaveFilePathToFolder()));

            CreateMap<HowDoI, HowDoIDto>().ReverseMap();
            CreateMap<HowDoIDtoFile, HowDoI>().ForMember(dest => dest.Icon, opt => opt.MapFrom(src => src.Icon.SaveFilePathToFolder()));

            CreateMap<QuickLinks, QuickLinkDto>().ReverseMap();
            CreateMap<QuickLinkDtoFile, QuickLinks>().ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.Image.SaveFilePathToFolder()));


        }
    }
  
}
