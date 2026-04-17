using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record ParceiroAppResponseDTO(
    long Id,
    string Nome,
    decimal PercentualComissao,
    decimal? TaxaFixa
)
{
    public static ParceiroAppResponseDTO? FromEntity(ParceiroApp? parceiro)
    {
        if (parceiro == null) return null;

        return new ParceiroAppResponseDTO(
            parceiro.Id,
            parceiro.Nome,
            parceiro.PercentualComissao,
            parceiro.TaxaFixa
        );
    }
}