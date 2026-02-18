namespace DrawShowcaseAPI.Models.Helpers {
    public class CategoriesArtist {
        public int artistId { get; set; }
        public Artist Artist { get; set; }

        public int categoryId { get; set; }
        public Categories Categories { get; set; }
    }
}
