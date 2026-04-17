using FoodFlowApi.Models;

namespace FoodFlowApi.DTOs;

public record AuthUsuarioDTO(
    string Login,
    string Senha,
    Perfil Perfil
);