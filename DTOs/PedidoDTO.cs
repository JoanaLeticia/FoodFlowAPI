using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record PedidoDTO(
    [Required(ErrorMessage = "O campo período não pode ser nulo.")]
    int IdPeriodo,
    
    [MinLength(1, ErrorMessage = "O pedido deve conter ao menos um item.")]
    List<long> IdsItens,
    
    [Required(ErrorMessage = "O campo tipo de atendimento não pode ser nulo.")]
    int IdTipoAtendimento,
    
    int? NumeroMesa,
    string? NomeRetirada,
    long? IdEndereco,
    long? IdParceiro
);