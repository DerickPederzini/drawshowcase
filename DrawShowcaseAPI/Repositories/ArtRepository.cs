using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Models.Helpers;
using DrawShowcaseAPI.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DrawShowcaseAPI.Repositories
{
    public class ArtRepository : IArtRepository {

        private readonly ArtDbContext _context;
        private readonly ArtistRepository _Artistrepository;

        public ArtRepository(ArtDbContext context) {
            _context = context;
        }

        public async Task<Art> AddAsync(Art art) {
            await _context.AddAsync(art);
            var Artist = await _context.Artists.FindAsync(art.ArtistId);
            art.Artist = Artist;
            await _context.SaveChangesAsync();
            
            
            return art;
        }

        public async Task<List<Art>> GetAllAsync(QueryObject? query) {
            var arts = _context.Arts
                .Include(a => a.Artist)
                .Include(c => c.categories)
                .ThenInclude(ca => ca.Categories)
                .AsQueryable();
            
            
            if (query != null) {
                if (!string.IsNullOrEmpty(query.artName)) {
                    arts = arts.Where(s => s.title.Contains(query.artName));
                }
                
                if (!string.IsNullOrEmpty(query.artistName)) {
                    arts = arts.Where(s => s.Artist.name.Contains(query.artistName));
                }
                
                if (!string.IsNullOrEmpty(query.text)) {
                    arts = arts.Where(s => s.title.Contains(query.text)).Where(s => s.Artist.name.Contains(query.text));
                }

                // if (query.start != null) {
                //     arts = arts.Where(s => s.)
                // }

                // if (query.end != DateTime.Now) {
                //     arts = arts
                // }
                
                if (query.Categories != null) {
                    arts = arts.Where(a => a.categories.Any(c => query.Categories.Contains(c.categoryId)));
                }
                
            }
            
            var skipNumber = (query.PageNumber - 1) * query.PageSize; 
                
            return await arts.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<Art?> GetByIdAsync(int id) {
           return await _context.Arts.Include(a => a.Artist).FirstOrDefaultAsync(art => art.Id == id);
        }

        public async Task<Art?> Remove(int id) {
            throw new NotImplementedException();
        }

        public async Task<Art?> Update(int id, CreateArtDTO art) {
            throw new NotImplementedException();
        }
    }
}
