namespace ClassLibraryTicketManutenzione.Models;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("idempotency_keys", Schema = "dbo")]
[Index(nameof(Key),
    nameof(IdUtenza),
    nameof(Endpoint),
    Name = "idempotency_keys_key_IDX",
    IsUnique =true)]
public class IdempotencyKey
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [Column("key", TypeName = "varchar(100)")]
    [MaxLength(100)]
    public string Key { get; set; } = null!;

    [Column("id_utenza")]
    public int? IdUtenza { get; set; }

    [Required]
    [Column("endpoint", TypeName = "varchar(250)")]
    [MaxLength(250)]
    public string Endpoint { get; set; } = null!;

    [Required]
    [Column("hash_richiesta", TypeName = "varchar(64)")]
    [MaxLength(64)]
    public string HashRichiesta { get; set; } = null!;

    [Required]
    [Column("body_richiesta", TypeName = "nvarchar(max)")]
    public string BodyRichiesta { get; set; } = null!;

    [Required]
    [Column("status_code")]
    public int StatusCode { get; set; }

    [Required]
    [Column("data_creazione", TypeName = "datetime2(0)")]
    public DateTime DataCreazione { get; set; }

    [Required]
    [Column("data_scadenza", TypeName = "datetime2(0)")]
    public DateTime DataScadenza { get; set; }
    
    [Required]
    [Column("stato", TypeName = "varchar(20)")]
    [MaxLength(20)]
    public string Stato { get; set; } = "COMPLETED";

    [Column("data_scadenza_prenotazione", TypeName = "datetime2(0)")]
    public DateTime? DataScadenzaPrenotazione { get; set; }

    [ForeignKey(nameof(IdUtenza))]
    public Utenza? Utenza { get; set; }
}