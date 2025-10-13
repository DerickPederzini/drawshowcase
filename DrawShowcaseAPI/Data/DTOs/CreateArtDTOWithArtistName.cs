using DrawShowcaseAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace DrawShowcaseAPI.Data.DTOs {
    public class CreateArtDTOWithArtistName {
        [Required]
        public string url { get; set; }
        [Required]
        public string artistName { get; set; }
        [Required]
        [EnumDataType(enumType: typeof(string))]
        public Visibility visibility { get; set; }
        public string? description { get; set; }
        public List<Categories>? categories { get; set; }

    }
}
