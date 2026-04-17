using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

public class AtendimentoPresencial : Atendimento
{
    [Column("numero_mesa")]
    public int? NumeroMesa { get; set; }

    public override decimal CalcularTaxa()
    {
        return 0m;
    }
}