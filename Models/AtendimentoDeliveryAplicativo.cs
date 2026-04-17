using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

public class AtendimentoDeliveryAplicativo : Atendimento
{
    [Column("parceiro_id")]
    public long? ParceiroId { get; set; }

    [ForeignKey("ParceiroId")]
    public virtual ParceiroApp Parceiro { get; set; }

    [Column("endereco_entrega_id")]
    public long EnderecoEntregaId { get; set; }

    [ForeignKey("EnderecoEntregaId")]
    public virtual Endereco EnderecoEntrega { get; set; }

    public override decimal CalcularTaxa()
    {
        return Parceiro != null ? Parceiro.CalcularTaxa() : 0m;
    }
}