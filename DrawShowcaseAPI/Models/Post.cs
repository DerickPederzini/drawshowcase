namespace DrawShowcaseAPI.Models;

public class Post {
    public int Id { get; set; }
    public List<Art> Art { get; set; }
    public int UserId;
    public Artist Artist { get; set; }

    public Post(Artist artist, List<Art> art) {
        Art = art;
        Artist = artist;
    }
    
}