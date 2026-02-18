using AutoMapper;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Models.Helpers;

namespace DrawShowcaseAPI.Profiles {
    public class ArtProfile : Profile {

        public ArtProfile() {
            CreateMap<CategoriesArt, Categories>();
            CreateMap<Categories, CategoriesDTO>();
            CreateMap<Art, ArtDTO>().ForMember(member => member.Artist, opt => opt.MapFrom(src => src.Artist ));
            CreateMap<Art, ArtDTO>().ForMember(member => member.categories, opt => opt.MapFrom(src => src.categories.Select(c => c.Categories)));
            CreateMap<CreateArtDTO, Art>();
            CreateMap<Art, CreateArtDTO>();
            CreateMap<ArtDTO, CreateArtDTO>();
            CreateMap<ArtDTO, Art>();
        }
    }
}
