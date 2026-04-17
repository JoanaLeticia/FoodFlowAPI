using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record EstadoDTO(
    [Required(ErrorMessage = "O campo nome não pode ser nulo.")]
    string Nome,
    [Required(ErrorMessage = "O campo sigla não pode ser nulo")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "A sigla deve ter 2 dígitos")]
    string Sigla
);