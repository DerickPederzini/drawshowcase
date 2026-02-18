using DrawShowcaseAPI.Models.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrawShowcaseAPI.Models {
    public class Art {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public string url { get; set; }
        public string title { get; set; }
        public string? description { get; set; }
        public List<CategoriesArt> categories { get; set; }
        public long likes { get; set; }
        [EnumDataType(enumType: typeof(string))]
        public Visibility visibility { get; set; }

        public int ArtistId { get; set; }
        public Artist Artist { get; set; }

        public Art () {

        }


    }
}
