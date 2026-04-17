using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record TelefoneResponseDTO(
    long Id,
    string CodArea,
    string Numero,
    long? ClienteId)
{
    public static TelefoneResponseDTO FromEntity(Telefone telefone) =>
        new(
            telefone.Id,
            telefone.CodArea,
            telefone.Numero,
            telefone.IdCliente
        );
}