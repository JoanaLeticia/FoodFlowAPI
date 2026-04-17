using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record ParceiroAppDTO(
    [Required(ErrorMessage = "O campo nome não pode ser nulo.")]
    string Nome,
    
    [Required(ErrorMessage = "O campo percentual de comissão não pode ser nulo.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O percentual deve ser positivo.")]
    decimal PercentualComissao,
    
    decimal? TaxaFixa
);