using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record MunicipioResponseDTO(
        long Id,
        string Nome,
        EstadoResponseDTO? Estado
    )
{
    public static MunicipioResponseDTO FromEntity(Municipio municipio)
    {
        if (municipio == null) return null;

        return new(
            municipio.Id,
            municipio.Nome,
            municipio.Estado != null ? EstadoResponseDTO.FromEntity(municipio.Estado) : null
        );
    }
}