using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClassLibraryTicketManutenzione.Models;

[Table("ruoli",Schema ="dbo")]
[Index(nameof(NomeRuolo),Name ="ruoli_unique",IsUnique =true)]
public class Ruolo
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id {  get; set; }

    
    [Required]
    [Column("ruolo")]
    [MaxLength(100)]
    public string NomeRuolo { get; set; } = string.Empty;

    public ICollection<Utenza> Utenza { get; set; } = new List<Utenza>();
}