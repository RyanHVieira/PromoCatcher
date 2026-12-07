using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PromoCatcher.Models;

[Table("users")]
public class User{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("discord_id")]
    public string DiscordId { get; set; } = null!;

    public ICollection<Filter> Filters { get; set; } = new List<Filter>();
}