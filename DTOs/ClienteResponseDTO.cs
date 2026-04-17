using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record ClienteResponseDTO(
    long? Id,
    string? Nome,
    string? Email,
    List<TelefoneResponseDTO>? ListaTelefone,
    List<EnderecoResponseDTO>? ListaEndereco)
{
    public static ClienteResponseDTO FromEntity(Cliente? cliente)
    {
        if (cliente == null)
            return new ClienteResponseDTO(null, null, null, null, null);

        return new ClienteResponseDTO(
            cliente.Id,
            cliente.Nome,
            cliente.Email,
            cliente.Telefones?.Select(t => TelefoneResponseDTO.FromEntity(t)).ToList(),
            cliente.Enderecos?.Select(e => EnderecoResponseDTO.FromEntity(e)).ToList()
        );
    }
}