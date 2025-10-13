using AutoMapper;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;

namespace DrawShowcaseAPI.Profiles {
    public class ArtistProfile : Profile {

        public ArtistProfile() {
            
            CreateMap<Artist, ArtistDTO>();
            CreateMap<ArtistDTO, Artist>();
            CreateMap<CreateArtistDTO, Artist>();
            CreateMap<Artist, CreateArtistDTO>();
            CreateMap<UpdateArtistDTO, Artist>();
            CreateMap<Artist, UpdateArtistDTO>();
        
        }


    }
}
