using FoodFlowApi.DTOs;
using FoodFlowApi.Models;

namespace FoodFlowApi.Services;

public interface IItemCardapioService
{
    Task<ItemCardapioResponseDTO> Create(ItemCardapioDTO dto);
    Task<ItemCardapioResponseDTO> Update(ItemCardapioDTO dto, long id);
    Task Delete(long id);
    Task<ItemCardapioResponseDTO?> FindById(long id);
    Task<List<ItemCardapioResponseDTO>> FindAll(int page, int pageSize, string? sort);
    Task<ItemCardapioResponseDTO> SalvarImagem(long id, string nomeImagem);
    Task<List<ItemCardapioResponseDTO>> FindByNome(string nome, int page, int pageSize, string? sort);
    Task<List<ItemCardapioResponseDTO>> BuscarPorPeriodo(string nomePeriodo, int page, int size, string? sort, double? precoMax);
    Task<List<ItemCardapioResponseDTO>> FindByPeriodo(TipoPeriodo periodo);
    Task<long> Count();
    Task<long> Count(string nome);
    Task<long> CountPorPeriodo(string nomePeriodo, double? precoMax);
    Task<Dictionary<string, object>> GetFiltrosPorPeriodo(string nomePeriodo);
}