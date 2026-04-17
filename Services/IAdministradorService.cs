using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IAdministradorService
{
    Task<AdministradorResponseDTO> Create(AdministradorDTO dto);
    Task<AdministradorResponseDTO> Update(AdministradorDTO dto, long id);
    Task Delete(long id);

    Task<AdministradorResponseDTO?> FindById(long id);
    Task<List<AdministradorResponseDTO>> FindAll(int page, int size);
    Task<List<AdministradorResponseDTO>> FindByNome(string nome, int page, int size, string? sort);

    Task<long> Count();
    Task<long> Count(string nome);

    Task<UsuarioResponseDTO> Login(string email, string senha);
}