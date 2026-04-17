using FoodFlowApi.DTOs;
using FoodFlowApi.Models;

namespace FoodFlowApi.Services;

public interface IReservaService
{
    Task<ReservaResponseDTO> Create(ReservaDTO dto, long usuarioId);
    Task<ReservaResponseDTO> Update(ReservaDTO dto, long id);
    Task Delete(long id);
    Task Delete(long id, string login);
    Task<ReservaResponseDTO?> FindById(long id);
    Task<ReservaResponseDTO?> FindByCodigoConfirmacao(string codigo);
    Task<List<ReservaResponseDTO>> FindByUsuarioId(long usuarioId, int page, int pageSize);
    Task<List<ReservaResponseDTO>> FindReservasFuturas(long usuarioId);
    Task<long> CountByUsuarioId(long usuarioId);
    Task<List<DisponibilidadeMesaResponse>> VerificarDisponibilidade(DateOnly data, int numeroPessoas);
    Task<Mesa?> EncontrarMesaDisponivel(DateTime dataHora, int numeroPessoas);
    Task<ReservaResponseDTO> CreateConvidado(ReservaConvidadoDTO dto);
    Task<List<ReservaResponseDTO>> FindByClienteEmail(string email);
}