namespace DrawShowcaseAPI.Data.DTOs {
    public class ArtistDTO {

        public int Id { get; set; }
        public string name { get; set; }

        public ArtistDTO(int id, string name) {
            Id = id;
            this.name = name;
        }

        public ArtistDTO() { }

    }
}
