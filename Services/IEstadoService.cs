using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IEstadoService
{
    Task<EstadoResponseDTO> Create(EstadoDTO estadoDto);
    Task<EstadoResponseDTO> Update(EstadoDTO dto, long id);
    Task Delete(long id);

    Task<EstadoResponseDTO?> FindById(long id);
    Task<EstadoResponseDTO?> FindBySigla(string sigla);
    Task<List<EstadoResponseDTO>> FindAll(int page, int size);
    Task<List<EstadoResponseDTO>> FindByNome(string nome, int page, int size, string? sort);
    
    Task<long> Count();
    Task<long> Count(string nome);
}