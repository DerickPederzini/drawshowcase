using System.ComponentModel.DataAnnotations;

namespace DrawShowcaseAPI.Data.DTOs;

public class CreateArtRequestDTO {
    [Required]
    public CreateArtDTO ArtDto { get; set; }
    public List<int>? Categories { get; set; }
}