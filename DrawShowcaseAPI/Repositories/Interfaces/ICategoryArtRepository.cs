using DrawShowcaseAPI.Models.Helpers;

namespace DrawShowcaseAPI.Repositories.Interfaces
{
    public interface ICategoryArtRepository
    {
        Task<List<CategoriesArt>> addTagAsync(int artId, List<int> categoryId);
        Task<List<CategoriesArt?>> updateTagAsync(int artId, List<int> categoryId);
        Task<List<CategoriesArt?>> deleteTagAsync(int artId, List<int> categoryId);
    }
}
