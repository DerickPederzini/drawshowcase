using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;

namespace DrawShowcaseAPI.Repositories.Interfaces
{
    public interface IArtistRepository
    {
        Task<Artist?> GetByIdAsync(int id);
        Task<List<Artist>> GetAllAsync();
        Task<Artist> AddAsync(Artist artist);
        Task<Artist?> Update(int id, UpdateArtistDTO artist);
        Task<Artist?> Remove(int id);
        Task<bool> ArtistExists(int id);
    }
}
