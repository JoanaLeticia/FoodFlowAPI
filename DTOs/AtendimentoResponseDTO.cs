using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record AtendimentoResponseDTO(
    long Id,
    TipoAtendimento Tipo,
    decimal Taxa,
    int? NumeroMesa,
    EnderecoResponseDTO? EnderecoEntrega,
    ParceiroAppResponseDTO? Parceiro
)
{
    public static AtendimentoResponseDTO? FromEntity(Atendimento? atendimento)
    {
        if (atendimento == null) return null;

        return atendimento switch
        {
            AtendimentoPresencial p => new AtendimentoResponseDTO(
                p.Id, TipoAtendimento.PRESENCIAL, p.CalcularTaxa(), p.NumeroMesa, null, null),

            AtendimentoDeliveryProprio d => new AtendimentoResponseDTO(
                d.Id, TipoAtendimento.DELIVERY_PROPRIO, d.CalcularTaxa(), null,
                EnderecoResponseDTO.FromEntity(d.EnderecoEntrega), null),

            AtendimentoDeliveryAplicativo a => new AtendimentoResponseDTO(
                a.Id, TipoAtendimento.DELIVERY_APLICATIVO, a.CalcularTaxa(), null,
                EnderecoResponseDTO.FromEntity(a.EnderecoEntrega),
                ParceiroAppResponseDTO.FromEntity(a.Parceiro)),

            _ => new AtendimentoResponseDTO(atendimento.Id, TipoAtendimento.PRESENCIAL, 0, null, null, null)
        };
    }
}