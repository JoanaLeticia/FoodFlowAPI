using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record PedidoResponseDTO(
    long Id,
    long? IdCliente,
    string? NomeCliente,
    string? EmailCliente,
    List<ItemCardapioResponseDTO> Itens,
    AtendimentoResponseDTO? Atendimento,
    StatusPedido Status,
    DateTime DataPedido,
    TipoPeriodo Periodo,
    decimal Subtotal,
    decimal TaxaEntrega,
    decimal ValorTotal
)
{
    public static PedidoResponseDTO? FromEntity(Pedido? pedido, SugestaoChefe? sugestaoDoDia = null)
    {
        if (pedido == null) return null;

        decimal subtotalCorreto = 0;
        var itensDTO = new List<ItemCardapioResponseDTO>();

        foreach (var item in pedido.Itens)
        {
            bool isSugestao = sugestaoDoDia != null && sugestaoDoDia.IsItemSugestao(item, Enum.Parse<TipoPeriodo>(pedido.Periodo));

            if (isSugestao)
                subtotalCorreto += item.CalcularPrecoComDesconto();
            else
                subtotalCorreto += item.PrecoBase;

            itensDTO.Add(ItemCardapioResponseDTO.FromEntity(item, isSugestao)!);
        }

        decimal taxaEntrega = pedido.Atendimento?.CalcularTaxa() ?? 0;
        decimal valorTotalCorreto = subtotalCorreto + taxaEntrega;

        return new PedidoResponseDTO(
            pedido.Id,
            pedido.Cliente?.Id,
            pedido.Cliente?.Nome,
            pedido.Cliente?.Email,
            itensDTO,
            AtendimentoResponseDTO.FromEntity(pedido.Atendimento),
            pedido.Status,
            pedido.DataPedido,
            Enum.Parse<TipoPeriodo>(pedido.Periodo),
            subtotalCorreto,
            taxaEntrega,
            valorTotalCorreto
        );
    }
}