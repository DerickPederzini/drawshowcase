using DrawShowcaseAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DrawShowcaseAPI.Data.DTOs {
    public class CreateArtDTO {
        [Required]
        public string url { get; set; }
        [Required]
        public int artistId { get; set; }
        [Required]
        public string title { get; set; }
        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Visibility visibility { get; set; }
        public string? description { get; set; }
        public List<Categories>? categories { get; set; }


    }
}
