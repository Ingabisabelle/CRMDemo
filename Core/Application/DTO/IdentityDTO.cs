using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;

namespace Application.DTO
{
    public class RegisterUserDTO
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; }
    }

    public class LoginDTO
    {
        [Required(ErrorMessage =  "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string UserName { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe {get; set;} = false;
        public string? Email { get; set; }
    }
    public class UserDetailDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool EmailConfirmed { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
      public class UserUpdateDTO
    {
        [Required(ErrorMessage ="First Name is required")]
        public string FirstName { get; set; }
         [Required(ErrorMessage ="Last Name is required")]
        public string LastName { get; set; }

         public string? PhoneNumber { get; set; }
         public DateTime UpdatedAt { get; set; }

    }




}