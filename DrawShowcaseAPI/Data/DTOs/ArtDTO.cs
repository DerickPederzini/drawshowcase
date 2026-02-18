using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Models.Helpers;

namespace DrawShowcaseAPI.Data.DTOs {
    public class ArtDTO {
        public int Id { get; set; }
        public string url { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public List<CategoriesDTO> categories { get; set; }
        public ArtistDTO Artist { get; set; }

        public ArtDTO(int id, string url, ArtistDTO Artist) {
            Id = id;
            this.url = url;
            this.Artist = Artist;
        }

        public ArtDTO() { }
    }
}
