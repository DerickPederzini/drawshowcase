using System.ComponentModel.DataAnnotations;

namespace DrawShowcaseAPI.Data.DTOs {
    public class LoginDTO {

        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }


    }
}
