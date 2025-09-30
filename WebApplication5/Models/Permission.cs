using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models
{
    public class Permission
    {
        public int PermissionID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public string Description { get; set; }

        public ICollection<User> Users { get; set; }
    }
}
