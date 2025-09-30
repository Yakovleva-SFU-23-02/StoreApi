using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        [Required]
        public ICollection<User> UserId { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        [StringLength(50)]
        public string Status { get; set; }
        [Required]
        public int TotalAmount { get; set; }

    }
}
