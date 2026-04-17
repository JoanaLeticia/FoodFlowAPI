using System.ComponentModel.DataAnnotations;
using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record UsuarioResponseDTO(
        long Id,
        string Nome,
        string Email,
        Perfil Perfil
    )
{
    public static UsuarioResponseDTO? FromEntity(Usuario? usuario)
    {
        return usuario == null ? null : new UsuarioResponseDTO(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Perfil
        );
    }
}