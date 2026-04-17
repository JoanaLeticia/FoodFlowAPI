using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record MesaResponseDTO(
        long Id,
        int? Numero,
        int? Capacidade
    )
{
    public static MesaResponseDTO? FromEntity(Mesa? mesa) =>
        mesa == null ? null : new MesaResponseDTO(
                mesa.Id,
                mesa.Numero,
                mesa.Capacidade
            );
}