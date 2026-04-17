using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("atendimentos")]
public abstract class Atendimento
{
    [Key]
    public long Id { get; set; }

    [Column("tipo_atendimento")]
    public string Tipo { get; set; }

    public virtual Pedido Pedido { get; set; }

    public abstract decimal CalcularTaxa();
}