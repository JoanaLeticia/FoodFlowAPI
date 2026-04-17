using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAdministradorService _administradorService;
    private readonly IClienteService _clienteService;
    private readonly IJwtService _jwtService;

    public AuthController(
        IAdministradorService administradorService,
        IClienteService clienteService,
        IJwtService jwtService)
    {
        _administradorService = administradorService;
        _clienteService = clienteService;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] AuthUsuarioDTO dto)
    {
        try
        {
            UsuarioResponseDTO? usuario = null;

            if (dto.Perfil == Perfil.ADMIN)
            {
                usuario = await _administradorService.Login(dto.Login, dto.Senha);
            }
            else if (dto.Perfil == Perfil.CLIENTE)
            {
                usuario = await _clienteService.Login(dto.Login, dto.Senha);
            }
            else
            {
                return NotFound("Perfil inválido");
            }

            var token = _jwtService.GenerateJwt(usuario);

            Response.Headers.Append("Authorization", $"Bearer {token}");

            return Ok(new
            {
                Usuario = usuario,
                Token = token
            });
        }
        catch (Exception ex)
        {
            return Unauthorized(new { Erro = ex.Message });
        }
    }

    [HttpPost("registrar")]
    public async Task<ActionResult> Registrar([FromBody] ClienteDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Senha))
        {
            return BadRequest(new { Erro = "Email e senha são obrigatórios" });
        }

        try
        {
            var usuarioRegistrado = await _clienteService.Registrar(dto);
            return StatusCode(StatusCodes.Status201Created, usuarioRegistrado);
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("já cadastrado"))
            {
                return Conflict(new { Erro = ex.Message });
            }

            return StatusCode(StatusCodes.Status500InternalServerError, new { Erro = "Erro durante o registro: " + ex.Message });
        }
    }
}