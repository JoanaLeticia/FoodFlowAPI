using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("municipio")]
public class Municipio
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(60)]
    public string Nome { get; set; }

    [Column("estado_id")]
    public long EstadoId { get; set; }

    [ForeignKey("EstadoId")]
    public virtual Estado Estado { get; set; }
}