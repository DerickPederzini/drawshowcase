namespace DrawShowcaseAPI.Data.DTOs {
    public class CategoriesDTO {
        public int Id { get; set; }
        public string category { get; set; }

        public CategoriesDTO(string category) {
            this.category = category;
        }

        public CategoriesDTO() { }

    }
}
