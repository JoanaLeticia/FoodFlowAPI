using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record MunicipioDTO(
    [Required(ErrorMessage = "O campo nome não pode ser nulo.")]
    string Nome,
    [Required(ErrorMessage = "O campo estado não pode ser nulo.")]
    long IdEstado
);