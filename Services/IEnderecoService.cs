using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IEnderecoService
{
    Task<EnderecoResponseDTO> Create(EnderecoDTO endereco);
    Task<EnderecoResponseDTO> Update(EnderecoDTO dto, long id);
    Task Delete(long id);

    Task<EnderecoResponseDTO?> FindById(long id);
    Task<List<EnderecoResponseDTO>> FindByMunicipio(long idMunicipio, int page, int pageSize, string? sort);
    Task<List<EnderecoResponseDTO>> FindAll(int page, int pageSize, string? sort);
    Task<List<EnderecoResponseDTO>> FindByLogradouro(string logradouro, int page, int pageSize, string? sort);
    Task<List<EnderecoResponseDTO>> FindByBairro(string bairro, int page, int pageSize, string? sort);
    Task<List<EnderecoResponseDTO>> FindByClienteId(long clienteId);

    Task<long> CountByBairro(string bairro);
    Task<long> Count();
    Task<long> Count(string logradouro);
}