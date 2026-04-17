using System.ComponentModel.DataAnnotations;
using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record AdministradorResponseDTO(
    long Id,
    string Nome,
    string Email,
    string Cpf,
    DateTime? DataNascimento)
{
    public static AdministradorResponseDTO FromEntity(Administrador adm) =>
        new(
            adm.Id,
            adm.Nome,
            adm.Email,
            adm.Cpf,
            adm.DataNascimento
        );
}