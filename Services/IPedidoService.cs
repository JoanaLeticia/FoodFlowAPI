using FoodFlowApi.DTOs;
using FoodFlowApi.Models;

namespace FoodFlowApi.Services;

public interface IPedidoService
{
    Task<PedidoResponseDTO> Create(PedidoDTO dto, string email);
    Task<PedidoResponseDTO> Update(PedidoDTO dto, long id);
    Task<PedidoResponseDTO> UpdateStatus(long id, StatusPedido novoStatus);
    Task Delete(long id);
    Task<PedidoResponseDTO?> FindById(long id);
    Task<List<PedidoResponseDTO>> FindByClienteId(long clienteId, int page, int pageSize);
    Task<List<PedidoResponseDTO>> PedidosUsuarioLogado(string email);
    Task<List<PedidoResponseDTO>> FindByStatus(StatusPedido status, int page, int size, string? sort);
    Task<List<PedidoResponseDTO>> FindAll(int page, int pageSize, string? sort);
    Task<long> Count();
    Task<long> CountByClienteId(long clienteId);
    Task<long> CountByStatus(StatusPedido status);
    Task<PedidoResponseDTO?> FindLastByUser(string email);
    Task<List<PedidoResponseDTO>> FindByClienteEmail(string email);
}