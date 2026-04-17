using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record EnderecoDTO(
    [Required(ErrorMessage = "O campo logradouro não pode ser nulo")]
    string Logradouro,
    [Required(ErrorMessage = "O campo número não pode ser nulo")]
    string Numero,
    string? Complemento,
    [Required(ErrorMessage = "O campo bairro não pode ser nulo")]
    string Bairro,
    [Required(ErrorMessage = "O campo CEP não pode ser nulo.")]
    [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "CEP inválido use esse modelo: 00000-000")]
    string Cep,
    [Required(ErrorMessage = "O campo município não pode ser nulo")]
    long IdMunicipio,
    long? IdCliente
);