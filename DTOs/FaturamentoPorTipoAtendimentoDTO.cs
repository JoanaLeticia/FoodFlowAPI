using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record FaturamentoPorTipoAtendimentoDTO(
    TipoAtendimento TipoAtendimento,
    decimal FaturamentoTotal,
    long QuantidadePedidos
);