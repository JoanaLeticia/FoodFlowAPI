namespace FoodFlowApi.DTOs;

public record DisponibilidadeMesaResponse(
    MesaResponseDTO Mesa,
    List<string> HorariosDisponiveis
);