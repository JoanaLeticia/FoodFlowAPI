namespace FoodFlowApi.DTOs;

public record ItemMaisVendidoDTO(
    string NomeItem,
    long QuantidadeVendida,
    decimal FaturamentoTotal
);