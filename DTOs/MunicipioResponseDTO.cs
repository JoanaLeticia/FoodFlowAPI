using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record MunicipioResponseDTO(
        long Id,
        string Nome,
        EstadoResponseDTO? Estado
    )
{
    public static MunicipioResponseDTO FromEntity(Municipio municipio) =>
        new(
            municipio.Id,
            municipio.Nome,
            municipio.Estado != null ? EstadoResponseDTO.FromEntity(municipio.Estado) : null
        );
}