using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication5.Models;

public class AdminLog
{
    public int LogID { get; set; }

    public int UserID { get; set; }

    [Required]
    [StringLength(100)]
    public string Action { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public string Details { get; set; }

    [ForeignKey("UserID")]
    public User User { get; set; }
}