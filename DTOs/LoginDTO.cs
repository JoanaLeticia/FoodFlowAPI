using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record LoginDTO(
    [Required(ErrorMessage = "O campo email não pode ser nulo.")]
    string Email,

    [Required(ErrorMessage = "O campo senha não pode ser nulo.")]
    string Senha
);