using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface ITelefoneService
{
    Task<TelefoneResponseDTO> Create(TelefoneDTO telefone);
    Task<TelefoneResponseDTO> Update(TelefoneDTO dto, long id);
    Task Delete(long id);
    
    Task<TelefoneResponseDTO?> FindById(long id);
    Task<List<TelefoneResponseDTO>> FindAll(int page, int pageSize, string? sort);
    Task<List<TelefoneResponseDTO>> FindByNumero(string numero, int page, int pageSize, string? sort);
    
    Task<long> Count();
    Task<long> Count(string numero);
}