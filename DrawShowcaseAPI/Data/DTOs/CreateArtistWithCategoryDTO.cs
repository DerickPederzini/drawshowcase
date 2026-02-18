namespace DrawShowcaseAPI.Data.DTOs {
    public class CreateArtistWithCategoryDTO {
    public CreateArtistDTO Artist { get; set; }
    public List<CategoriesDTO> Categories { get; set; }

    }
}
