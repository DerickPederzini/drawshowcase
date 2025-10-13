using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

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

        public async Task<List<Art>> GetAllAsync(QueryObject query) {
            var arts = _context.Arts
                .Include(a => a.Artist)
                .Include(c => c.categories)
                .AsQueryable();

            if (!string.IsNullOrEmpty(query.name)) {
                arts = arts.Where(s => s.title.Contains(query.name));
            }

            if (query.Categories != null) {
                arts = arts.Where(a => a.categories.Any(c => query.Categories.Contains(c.Categories)));
            }
                
            return await arts.ToListAsync();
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
