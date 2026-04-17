using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IClienteService
{
    Task<ClienteResponseDTO> Create(ClienteDTO clienteDto);
    Task<ClienteResponseDTO> Update(ClienteDTO clienteDto, long id);
    Task UpdatePartial(ClienteUpdateDTO dto, long id);
    Task Delete(long id);
    Task<UsuarioResponseDTO> Registrar(ClienteDTO clienteDto);

    Task<ClienteResponseDTO?> FindById(long id);
    Task<ClienteResponseDTO?> FindByEmail(string email);
    Task<List<EnderecoResponseDTO>> FindEnderecosByEmail(string email);
    
    Task<List<ClienteResponseDTO>> FindAll(int page, int size);
    Task<List<ClienteResponseDTO>> FindByNome(string nome, int page, int size, string? sort);
    
    Task<long> Count();
    Task<long> Count(string nome);

    Task<UsuarioResponseDTO> Login(string email, string senha);
}