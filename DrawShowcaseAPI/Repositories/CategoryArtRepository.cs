using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Models.Helpers;
using DrawShowcaseAPI.Repositories.Interfaces;

namespace DrawShowcaseAPI.Repositories
{
    public class CategoryArtRepository : ICategoryArtRepository {
                private readonly ArtDbContext _context;

        public CategoryArtRepository(ArtDbContext context) {
            _context = context;
        }

        public async Task<List<CategoriesArt>> addTagAsync(int artId, List<int> categoryId) {
            var newCategories = categoryId.Select(categoryId => new CategoriesArt {
                artId = artId,
                categoryId = categoryId
            }).ToList();

            await _context.CategoryArt.AddRangeAsync(newCategories);
            await _context.SaveChangesAsync();
            return newCategories;
        }

        public async Task<List<CategoriesArt?>> updateTagAsync(int artId, List<int> categoryId) {
            var oldCategories = _context.CategoryArt.Where(ca => ca.artId == artId);
            _context.CategoryArt.RemoveRange(oldCategories);

            var newCategories = categoryId.Select(categoryId => new CategoriesArt {
                artId = artId,
                categoryId = categoryId
            }).ToList();

            await _context.CategoryArt.AddRangeAsync(newCategories);
            await _context.SaveChangesAsync();
            return newCategories;

        }

        public async Task<List<CategoriesArt?>> deleteTagAsync(int artId, List<int> categoryId) {
            var oldCategories = _context.CategoryArt.Where(ca => ca.artId == artId).ToList();
            _context.CategoryArt.RemoveRange(oldCategories);

            await _context.SaveChangesAsync();

            return oldCategories;
        }

    }
}
