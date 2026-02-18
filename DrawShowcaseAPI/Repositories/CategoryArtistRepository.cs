using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Models.Helpers;
using DrawShowcaseAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DrawShowcaseAPI.Repositories
{
    public class CategoryArtistRepository : ICategoryArtistRepository {

        private readonly ArtDbContext _context;

        public CategoryArtistRepository(ArtDbContext context) {
            _context = context;
        }
        public async Task<List<CategoriesArtist>> addTagsAsync(int artistId, List<int> categoryIds) {
            var newCategories = categoryIds.Select(categoryId => new CategoriesArtist {
                artistId = artistId,
                categoryId = categoryId
            }).ToList();

            await _context.CategoriesArtists.AddRangeAsync(newCategories);
            await _context.SaveChangesAsync();

            return newCategories;
        }

        public async Task<List<CategoriesArtist>> updateTagsAsync(int artistId, List<int> categoryIds) {
            var oldCategories = _context.CategoriesArtists.Where(ca => ca.artistId == artistId);
            _context.CategoriesArtists.RemoveRange(oldCategories);

            var newCategories = categoryIds.Select(categoryId => new CategoriesArtist {
                artistId = artistId,
                categoryId = categoryId
            }).ToList();

            await _context.CategoriesArtists.AddRangeAsync(newCategories);
            await _context.SaveChangesAsync();

            return newCategories;
        }

        public async Task<List<CategoriesArtist>> deleteTagsAsync(int artistId) {
            var oldCategories = await _context.CategoriesArtists
                .Where(ca => ca.artistId == artistId)
                .ToListAsync();

            _context.CategoriesArtists.RemoveRange(oldCategories);
            await _context.SaveChangesAsync();

            return oldCategories;
        }

    }
}
