using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IUsuarioService
{
    Task<UsuarioResponseDTO?> UpdateNome(string email, string nome); // OK
    Task UpdateSenha(string login, string novaSenha, string senhaAtual); // OK
    
    Task<UsuarioResponseDTO?> FindById(long id); // OK
    Task<UsuarioResponseDTO?> FindByEmail(string email); // OK
    Task<UsuarioResponseDTO?> FindByEmailAndSenha(string email, string senha);
    Task<List<UsuarioResponseDTO>> FindAll(int page, int pageSize, string? sort); // OK
    Task<List<UsuarioResponseDTO>> FindByNome(string nome, int page, int size, string? sort);
    
    Task<long> Count(); // OK
    Task<long> Count(string nome);
}