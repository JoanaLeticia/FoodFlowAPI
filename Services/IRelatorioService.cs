using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IRelatorioService
{
    Task<List<FaturamentoPorTipoAtendimentoDTO>> GetFaturamentoPorTipoAtendimento(DateOnly inicio, DateOnly fim);
    Task<List<ItemMaisVendidoDTO>> GetItensMaisVendidos(DateOnly inicio, DateOnly fim, int limit);
    Task<List<ItemMaisVendidoDTO>> GetItensMaisVendidosComSugestao(DateOnly inicio, DateOnly fim, int limit);
    Task<List<ItemMaisVendidoDTO>> GetItensMaisVendidosSemSugestao(DateOnly inicio, DateOnly fim, int limit);
}