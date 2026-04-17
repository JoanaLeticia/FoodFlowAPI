using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record EnderecoResponseDTO(
    long Id,
    string Logradouro,
    string Numero,
    string? Complemento,
    string Bairro,
    string Cep,
    MunicipioResponseDTO? Municipio,
    long? ClienteId)
{
    public static EnderecoResponseDTO? FromEntity(Endereco? endereco)
    {
        if (endereco == null) return null;

            return new EnderecoResponseDTO(
                endereco.Id,
                endereco.Logradouro,
                endereco.Numero,
                endereco.Complemento,
                endereco.Bairro,
                endereco.Cep,
                MunicipioResponseDTO.FromEntity(endereco.Municipio),
                endereco.IdCliente
            );
    }
}