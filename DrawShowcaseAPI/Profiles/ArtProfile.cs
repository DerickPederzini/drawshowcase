using AutoMapper;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;

namespace DrawShowcaseAPI.Profiles {
    public class ArtProfile : Profile {

        public ArtProfile() {

            CreateMap<Art, ArtDTO>().ForMember(member => member.Artist, opt => opt.MapFrom(src => src.Artist));
            CreateMap<ArtDTO, Art>();
            CreateMap<CreateArtDTO, Art>();
            CreateMap<Art, CreateArtDTO>();
            CreateMap<CreateArtDTOWithArtistName, Art>();
            CreateMap<Art, CreateArtDTOWithArtistName>();

        }
     
    }
}
