using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("parceiros_app")]
public class ParceiroApp {
    [Key]
    public long Id { get; set; }
    public string Nome { get; set; }
    [Column("percentual_comissao")]
    public decimal PercentualComissao { get; set; }
    [Column("taxa_fixa")]
    public decimal? TaxaFixa { get; set; }
    public decimal CalcularTaxa() => TaxaFixa ?? 3.00m;
}