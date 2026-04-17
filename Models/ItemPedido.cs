using FoodFlowApi.Models;

public class ItemPedido
{
    public long Id { get; set; }
    public long PedidoId { get; set; }
    public long ItemCardapioId { get; set; }
    public int Quantidade { get; set; }
    public ItemCardapio Item { get; set; }
}