using DrawShowcaseAPI.Models.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DrawShowcaseAPI.Models {

    public class Artist {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id{ get; set; } 
        [Required(ErrorMessage = "artist must have a name!")]
        [StringLength(100)]
        public string name { get; set; }

        public ICollection<CategoriesArtist> CategoriesArtist { get; set; }

        public List<Art> Arts {  get; set; } = new List<Art>();
        
        public Artist() : base () {

        }




    }
}
