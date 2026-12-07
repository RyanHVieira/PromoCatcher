using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PromoCatcher.Models;

[Table("tags")]
public class Tags{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("tag", TypeName = "text[]")]
    public string[] Tag { get; set; } = [];

    [Required]
    [Column("filter_id")]
    public int FilterId { get; set; }

    [ForeignKey("FilterId")]
    public Filter Filter { get; set; } = null!;
}