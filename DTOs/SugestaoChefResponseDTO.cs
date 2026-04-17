using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record SugestaoChefResponseDTO(
    long Id,
    DateOnly Data,
    ItemCardapioResponseDTO? ItemAlmoco,
    ItemCardapioResponseDTO? ItemJantar
)
{
    public static SugestaoChefResponseDTO? FromEntity(SugestaoChefe? sugestao)
    {
        if (sugestao == null) return null;

        return new SugestaoChefResponseDTO(
            sugestao.Id,
            sugestao.Data,
            ItemCardapioResponseDTO.FromEntity(sugestao.ItemAlmoco, true),
            ItemCardapioResponseDTO.FromEntity(sugestao.ItemJantar, true)
        );
    }
}