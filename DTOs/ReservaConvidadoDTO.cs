using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record ReservaConvidadoDTO(
    [Required] DateTime DataHora,
    [Required] long IdMesa,
    [Required] int NumeroPessoas,
    [Required] string NomeConvidado,
    [Required] [EmailAddress] string EmailConvidado,
    [Required] string TelefoneConvidado
);