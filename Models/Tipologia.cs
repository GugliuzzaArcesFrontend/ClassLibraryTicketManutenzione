using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClassLibraryTicketManutenzione.Models;

[Table("tipologie",Schema ="dbo")]
[Index(nameof(NomeTipologia),
    Name ="tipologie_unique",
    IsUnique = true)]
public class Tipologia
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("tipologia")]
    [Required]
    [MaxLength(100)]
    public string NomeTipologia { get; set; } = string.Empty;
}
