using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;

namespace DrawShowcaseAPI.Service.Interfaces
{
    public interface IArtistService {
        Task<ArtistDTO?> GetArtistByIdAsync(int id);
        Task<IEnumerable<ArtistDTO>> GetAllArtistsAsync(QueryObject? queryObject);
        Task<ArtistDTO> CreateArtistAsync(CreateArtistDTO createArtistDTO);
        Task<ArtistDTO> CreateArtistWithCategoriesAsync(CreateArtistDTO createArtistDTO);
        Task<bool> UpdateArtistAsync(int id, UpdateArtistDTO updateArtistDTO);

    }
}
