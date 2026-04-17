using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FoodFlowApi.Models;

[Table("endereco")]
public class Endereco
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Logradouro { get; set; }

    [MaxLength(10)]
    public string Numero { get; set; }

    [MaxLength(80)]
    public string Complemento { get; set; }

    [Required]
    [MaxLength(80)]
    public string Bairro { get; set; }

    [Required]
    [MaxLength(9)]
    public string Cep { get; set; }

    [Column("id_cliente")]
    public long IdCliente { get; set; }

    [ForeignKey("IdCliente")]
    [JsonIgnore]
    public virtual Cliente Cliente { get; set; }

    [Column("municipio_id")]
    public long MunicipioId { get; set; }

    [ForeignKey("MunicipioId")]
    public virtual Municipio Municipio { get; set; }
}