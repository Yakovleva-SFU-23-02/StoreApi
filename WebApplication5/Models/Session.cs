using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models
{
    public class Session
    {
        public int SessionId { get; set; }
        [Required]
        public ICollection<User> UserId { get; set; }
        [Required]
        public int Token {  get; set; }
        [Required]
        public DateTime ExpiresAt { get; set; }
    }
}
