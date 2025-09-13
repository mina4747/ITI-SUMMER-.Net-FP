using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace FP.Models
{
    public class User
    {
        [Key]
        [DisplayName("user ID")]
        public int Id { get; set; }

        [DisplayName("First Name")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Name must be 2 to 20 characters only")]
        public string FName { get; set; }
       
        [DisplayName("Last Name")]
        [StringLength(20 , MinimumLength=2 , ErrorMessage ="Name must be 2 to 20 characters only")]
        public string LName { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [DisplayName("Email")]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        public string Email { get; set; }

        [DisplayName("Password")]
        [StringLength(100, MinimumLength=8 , ErrorMessage ="passwords must be 8 to 100 Characters")]
        public string password { get; set; }

    }
}


