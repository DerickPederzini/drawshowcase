using DrawShowcaseAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace DrawShowcaseAPI.Data.DTOs {
    public class CreateArtistDTO {
        [Required]
        [MinLength(1)]
        public string name { get; set; }
        public List<CategoriesDTO>? categories { get; set; }

    }
}
