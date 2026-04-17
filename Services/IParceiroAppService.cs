using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IParceiroAppService
{
    Task<ParceiroAppResponseDTO> Create(ParceiroAppDTO dto);
    Task<ParceiroAppResponseDTO> Update(ParceiroAppDTO dto, long id);
    Task Delete(long id);
    Task<ParceiroAppResponseDTO?> FindById(long id);
    Task<List<ParceiroAppResponseDTO>> FindAll(int page, int pageSize, string? sort);
    Task<List<ParceiroAppResponseDTO>> FindByNome(string nome, int page, int pageSize, string? sort);
    Task<long> Count();
    Task<long> Count(string nome);
}