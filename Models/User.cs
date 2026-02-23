using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models
{
    // this is my user class for the project 
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required!!!")]
        [StringLength(100, ErrorMessage = "too long man")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "bro this is not an email")] // had to google this validation thing
        public string Email { get; set; }

        public string Department { get; set; }
        
        // public string Password { get; set; } // TODO: add password later??
    }
}
