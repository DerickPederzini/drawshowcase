using DrawShowcaseAPI.Models.Helpers;

namespace DrawShowcaseAPI.Repositories.Interfaces
{
    public interface ICategoryArtistRepository
    {
        Task<List<CategoriesArtist?>> addTagsAsync(int artistId, List<int> categoryIds);
        Task<List<CategoriesArtist?>> updateTagsAsync(int artistId, List<int> categoryIds);
        Task<List<CategoriesArtist?>> deleteTagsAsync(int artistId);
    }
}
