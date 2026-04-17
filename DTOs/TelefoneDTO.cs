using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record TelefoneDTO(
    long? Id,
    [Required(ErrorMessage = "O campo Código de Área não pode ser nulo.")]
    string CodArea,
    [Required(ErrorMessage = "O campo número não pode ser nulo.")]
    string Numero,
    long? IdCliente
);