using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;
using DrawShowcaseAPI.Models;

namespace DrawShowcaseAPI.Repositories.Interfaces
{
    public interface IArtRepository
    {
        Task<Art?> GetByIdAsync(int id);
        Task<List<Art>> GetAllAsync(QueryObject? query);
        Task<Art> AddAsync(Art art);
        Task<Art?> Update(int id, CreateArtDTO art);
        Task<Art?> Remove(int id);


    }
}
