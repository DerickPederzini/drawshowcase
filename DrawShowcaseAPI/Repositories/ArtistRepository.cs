using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DrawShowcaseAPI.Repositories
{
    public class ArtistRepository : IArtistRepository {

        private readonly ArtDbContext _context;

        public ArtistRepository(ArtDbContext context) {
            _context = context;
        }

        public async Task<Artist?> GetByIdAsync(int id) {
               return await _context.Artists.FirstOrDefaultAsync(artist => artist.Id == id);
        }

        public Task<List<Artist>> GetAllAsync() {
           return _context.Artists
                        .ToListAsync();
        }

        public async Task<Artist> AddAsync(Artist artist) {
            await _context.Artists.AddAsync(artist);
            await _context.SaveChangesAsync();
            return artist;
        }

        public async Task<Artist?> Update(int id, UpdateArtistDTO artist) {
            var existingArtist = await _context.Artists.FirstOrDefaultAsync(x => x.Id == id);

            if (existingArtist == null) {
                return null;
            }

            existingArtist.name = artist.name;    

            await _context.SaveChangesAsync();

            return existingArtist;
        }

        public async Task<bool> ArtistExists(int id) {
            return await _context.Artists.FirstOrDefaultAsync(artist => artist.Id == id) != null;
        }

        public async Task<Artist?> Remove(int id) {
            var artist = await _context.Artists.FirstOrDefaultAsync(x => x.Id == id);
            if (artist == null) {
                return null;
            }
            _context.Artists.Remove(artist);
            await _context.SaveChangesAsync();
            return artist;

        }

    }
}
