using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("pedidos")]
public class Pedido
{
    [Key]
    public long Id { get; set; }

    public long ClienteId { get; set; }
    [ForeignKey("ClienteId")]
    public virtual Cliente Cliente { get; set; }

    public long? AtendimentoId { get; set; }
    [ForeignKey("AtendimentoId")]
    public virtual Atendimento Atendimento { get; set; }

    public virtual ICollection<ItemCardapio> Itens { get; set; } = new List<ItemCardapio>();

    public StatusPedido Status { get; set; } = StatusPedido.PENDENTE;

    [Column("data_pedido")]
    public DateTime DataPedido { get; set; } = DateTime.Now;

    public string Periodo { get; set; }

    [Column("valor_total")]
    public decimal ValorTotal { get; set; }


    public decimal CalcularValorTotal(dynamic sugestaoChefe)
    {
        decimal subtotal = 0;
        foreach (var item in Itens)
        {
            subtotal += item.PrecoBase;
        }
        decimal taxa = Atendimento?.CalcularTaxa() ?? 0m;
        this.ValorTotal = subtotal + taxa;
        return this.ValorTotal;
    }
}