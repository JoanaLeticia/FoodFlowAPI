using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IUsuarioService
{
    Task<UsuarioResponseDTO?> UpdateNome(string email, string nome);
    Task UpdateSenha(string login, string novaSenha, string senhaAtual);
    
    Task<UsuarioResponseDTO?> FindById(long id);
    Task<UsuarioResponseDTO?> FindByEmail(string email);
    Task<UsuarioResponseDTO?> FindByEmailAndSenha(string email, string senha);
    Task<List<UsuarioResponseDTO>> FindAll(int page, int pageSize, string? sort);
    Task<List<UsuarioResponseDTO>> FindByNome(string nome, int page, int size, string? sort);
    
    Task<long> Count();
    Task<long> Count(string nome);
}