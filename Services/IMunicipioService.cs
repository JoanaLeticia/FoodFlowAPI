using FoodFlowApi.DTOs;
using FoodFlowApi.Models;

namespace FoodFlowApi.Services;

public interface IMunicipioService
{
    Task<MunicipioResponseDTO> Create(MunicipioDTO municipioDto);
    Task<MunicipioResponseDTO> Update(MunicipioDTO dto, long id);
    Task Delete(long id);
    Task<MunicipioResponseDTO?> FindById(long id);
    Task<List<MunicipioResponseDTO>> FindAll(int page, int pageSize);
    Task<List<MunicipioResponseDTO>> FindByNome(string nome, int page, int pageSize, string? sort);
    Task<List<MunicipioResponseDTO>> FindByEstado(long idEstado, int page, int pageSize, string? sort);
    Task<long> Count();
    Task<long> Count(string nome);
    Task<List<Estado>> GetEstados();
    Task<List<MunicipioResponseDTO>> FindByEstado(long idEstado);
    Task<List<MunicipioResponseDTO>> FindByNome(string nome);
}