using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record ReservaDTO(
    [Required(ErrorMessage = "O campo data/hora não pode ser nulo.")]
    DateTime DataHora,
    
    [Required(ErrorMessage = "O campo mesa não pode ser nulo.")]
    long IdMesa,
    
    [Required(ErrorMessage = "O número de pessoas não pode ser nulo.")]
    [Range(1, int.MaxValue, ErrorMessage = "O número de pessoas deve ser positivo.")]
    int NumeroPessoas
);