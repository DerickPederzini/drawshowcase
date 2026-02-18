using DrawShowcaseAPI.Models.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrawShowcaseAPI.Models {
    public class Categories {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id {  get; set; }
        public string category {  get; set; }

        public ICollection<CategoriesArt> Arts { get; set; } 

        public ICollection<CategoriesArtist> Artists { get; set; }

    }
}
