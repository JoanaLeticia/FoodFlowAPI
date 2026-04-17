using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FoodFlowApi.Models;

[Table("telefone")]
public class Telefone
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [MaxLength(2)]
    [Column("cod_area")]
    public string CodArea { get; set; }

    [MaxLength(12)]
    public string Numero { get; set; }

    [Column("id_cliente")]
    public long IdCliente { get; set; }

    [ForeignKey("IdCliente")]
    [JsonIgnore]
    public virtual Cliente Cliente { get; set; }

    [NotMapped]
    public string NumeroCompleto => $"({CodArea}) {Numero}";
}