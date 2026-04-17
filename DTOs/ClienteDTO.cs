using System.ComponentModel.DataAnnotations;

namespace FoodFlowApi.DTOs;

public record ClienteDTO(
    [Required(ErrorMessage = "O campo nome não pode ser nulo.")]
    string Nome,

    [Required(ErrorMessage = "O campo email não pode ser nulo.")]
    [EmailAddress(ErrorMessage = "O campo email não está no formato correto!")]
    string Email,

    [Required(ErrorMessage = "O campo senha não pode ser nulo.")]
    string Senha,

    List<TelefoneDTO> ListaTelefone,
    List<EnderecoDTO> ListaEndereco
);