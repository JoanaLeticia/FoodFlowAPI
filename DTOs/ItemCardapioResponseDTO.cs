using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record ItemCardapioResponseDTO(
    long Id,
    string Nome,
    string Descricao,
    decimal PrecoBase,
    decimal? PrecoComDesconto,
    string NomeImagem,
    TipoPeriodo Periodo,
    bool IsSugestaoChefe
)
{
    public static ItemCardapioResponseDTO? FromEntity(ItemCardapio? item, bool isSugestaoChefe = false)
    {
        if (item == null) return null;

        decimal? precoFinalComDesconto = isSugestaoChefe
            ? item.CalcularPrecoComDesconto()
            : null;

        Enum.TryParse<TipoPeriodo>(item.Periodo.ToString(), true, out var periodoEnum);

        return new ItemCardapioResponseDTO(
            item.Id,
            item.Nome,
            item.Descricao,
            item.PrecoBase,
            precoFinalComDesconto,
            item.NomeImagem,
            periodoEnum,
            isSugestaoChefe
        );
    }
}