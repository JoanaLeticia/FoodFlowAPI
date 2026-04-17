using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record EstadoResponseDTO(
        long Id,
        string Nome,
        string Sigla
    )
{
    public static EstadoResponseDTO FromEntity(Estado estado) {
        if (estado == null) return null;

        return new(
            estado.Id,
            estado.Nome,
            estado.Sigla
        );
    }
}