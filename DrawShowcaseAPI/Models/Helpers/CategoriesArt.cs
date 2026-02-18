namespace DrawShowcaseAPI.Models.Helpers {
    public class CategoriesArt {
        public int artId { get; set; }
        public Art Art { get; set; }

        public int categoryId { get; set; }
        public Categories Categories { get; set; }

    }
}
