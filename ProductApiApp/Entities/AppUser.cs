using System.ComponentModel.DataAnnotations;

namespace ProductApiApp.Entities
{
    public class AppUser
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; } = default!;

        [Required]
        public byte[] PasswordHash { get; set; } = default!;

        [Required]
        public byte[] PasswordSalt { get; set; } = default!;
    }
}
