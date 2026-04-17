using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

public class AtendimentoDeliveryProprio : Atendimento
{
    [Column("endereco_entrega_id")]
    public long EnderecoEntregaId { get; set; }

    [ForeignKey("EnderecoEntregaId")]
    public virtual Endereco EnderecoEntrega { get; set; }

    [Column("taxa_entrega")]
    public decimal TaxaEntrega { get; set; } = 5.00m;

    public override decimal CalcularTaxa()
    {
        return TaxaEntrega;
    }
}