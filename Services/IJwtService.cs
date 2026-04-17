using FoodFlowApi.DTOs;

namespace FoodFlowApi.Services;

public interface IJwtService
{
    string GenerateJwt(UsuarioResponseDTO dto);
}