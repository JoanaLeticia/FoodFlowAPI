using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record ReservaResponseDTO(
    long Id,
    string? NomeReservante,
    string? EmailReservante,
    string? TelefoneReservante,
    MesaResponseDTO? Mesa,
    DateTime DataHora,
    int? NumeroPessoas,
    string? CodigoConfirmacao
)
{
    public static ReservaResponseDTO? FromEntity(Reserva? reserva)
    {
        if (reserva == null) return null;

        string? nome = null;
        string? email = null;
        string? telefone = null;

        if (reserva.Usuario != null)
        {
            nome = reserva.Usuario.Nome;
            email = reserva.Usuario.Email;
            
            // Verificação de tipo com Pattern Matching (C# 7.0+)
            if (reserva.Usuario is Cliente cliente && cliente.Telefones != null && cliente.Telefones.Any())
            {
                telefone = cliente.Telefones.First().NumeroCompleto;
            }
        }
        else
        {
            nome = reserva.NomeConvidado;
            email = reserva.EmailConvidado;
            telefone = reserva.TelefoneConvidado;
        }

        return new ReservaResponseDTO(
            reserva.Id,
            nome,
            email,
            telefone,
            MesaResponseDTO.FromEntity(reserva.Mesa),
            reserva.DataHora,
            reserva.NumeroPessoas,
            reserva.CodigoConfirmacao
        );
    }
}