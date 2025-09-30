using System.ComponentModel.DataAnnotations;
using WebApplication5.Models;

public class Group
{
    public int GroupID { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; }

    public string Description { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}