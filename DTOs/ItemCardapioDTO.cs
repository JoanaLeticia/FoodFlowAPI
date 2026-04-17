using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record ItemCardapioDTO(
    [Required(ErrorMessage = "O campo nome não pode ser nulo.")]
    string Nome,

    [Required(ErrorMessage = "O campo descrição não pode ser nulo.")]
    string Descricao,

    [Required(ErrorMessage = "O campo preço não pode ser nulo.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser positivo.")]
    decimal PrecoBase,

    [Required(ErrorMessage = "O campo período não pode ser nulo.")]
    int IdPeriodo
);