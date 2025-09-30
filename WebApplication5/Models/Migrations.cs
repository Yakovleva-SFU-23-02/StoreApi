using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models
{
    public class Migrations
    {
        public int MigrationId { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        public DateTime AppliedAt { get; set; }

    }
}
