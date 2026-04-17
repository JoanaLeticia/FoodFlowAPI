using System.ComponentModel.DataAnnotations;
using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record AdministradorDTO(
    [Required(ErrorMessage = "Digite o seu nome.")]
    string Nome,

    [Required(ErrorMessage = "Digite o seu e-mail.")]
    [EmailAddress(ErrorMessage = "O e-mail fornecido não está formatado corretamente!")]
    string Email,

    [Required(ErrorMessage = "Digite a senha.")]
    string Senha,

    [Required(ErrorMessage = "Digite o seu CPF.")]
    [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "CPF não está no formato correto!")]
    string Cpf,

    DateTime? DataNascimento
);