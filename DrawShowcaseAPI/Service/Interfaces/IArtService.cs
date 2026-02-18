using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;

namespace DrawShowcaseAPI.Service.Interfaces {
    public interface IArtService {
        Task<IEnumerable<ArtDTO>> GetAllArtAsync(QueryObject? queryObject);
        Task<ArtDTO?> GetArtByIdAsync(int id);
        Task<ArtDTO> CreateArtAsync(CreateArtRequestDTO createArtDTO);
        Task<bool> UpdateArtAsync(int id, UpdateArtDTO updateArtDTO);

    }

    public class UpdateArtDTO {
    }
}
