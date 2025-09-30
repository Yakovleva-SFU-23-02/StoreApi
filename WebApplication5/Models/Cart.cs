using System.ComponentModel.DataAnnotations.Schema;
using WebApplication5.Models;

public class Cart
{
    public int CartID { get; set; }

    public int UserID { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("UserID")]
    public User User { get; set; }

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    [NotMapped]
    public decimal TotalAmount => CartItems?.Sum(ci => ci.Quantity * ci.Product.Price) ?? 0;
}