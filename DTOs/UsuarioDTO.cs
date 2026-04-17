using System.ComponentModel.DataAnnotations;
using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record UsuarioDTO(
    [Required(ErrorMessage = "O campo email é obrigatório.")]
    [EmailAddress] 
    string Email,

    [Required(ErrorMessage = "O campo senha é obrigatório.")]
    string Senha,

    [Required(ErrorMessage = "O perfil deve ser informado.")]
    int IdPerfil,

    string Nome
);