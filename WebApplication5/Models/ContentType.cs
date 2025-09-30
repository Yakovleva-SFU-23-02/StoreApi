using System.ComponentModel.DataAnnotations;

public class ContentType
{
    public int ContentTypeID { get; set; }

    [Required]
    [StringLength(50)]
    public string TypeName { get; set; }

    public string Description { get; set; }
}