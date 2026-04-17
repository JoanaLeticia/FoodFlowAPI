using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/reservas")]
public class ReservaController : ControllerBase
{
    private readonly IReservaService _reservaService;
    private readonly IUsuarioService _usuarioService;

    public ReservaController(
        IReservaService reservaService,
        IUsuarioService usuarioService)
    {
        _reservaService = reservaService;
        _usuarioService = usuarioService;
    }

    private string ObterEmailLogado()
    {
        // Procura no padrão traduzido do .NET ou no formato original do JWT
        var email = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                 ?? User.FindFirst(ClaimTypes.Email)?.Value;

        return email ?? throw new UnauthorizedAccessException("Email não encontrado no token.");
    }

    private async Task<long> GetUsuarioIdLogado()
    {
        var email = ObterEmailLogado();
        var usuario = await _usuarioService.FindByEmail(email);
        if (usuario == null) throw new UnauthorizedAccessException("Usuário não encontrado.");
        return usuario.Id;
    }

    [HttpPost]
    [Authorize(Roles = "Cliente,Admin")] // "User" no Java foi mapeado para "Cliente"
    public async Task<ActionResult<ReservaResponseDTO>> Create([FromBody] ReservaDTO dto)
    {
        try
        {
            long usuarioId = await GetUsuarioIdLogado();
            var response = await _reservaService.Create(dto, usuarioId);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPost("convidado")]
    [AllowAnonymous]
    public async Task<ActionResult<ReservaResponseDTO>> CreateConvidado([FromBody] ReservaConvidadoDTO dto)
    {
        try
        {
            var response = await _reservaService.CreateConvidado(dto);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<ReservaResponseDTO>> Update(long id, [FromBody] ReservaDTO dto)
    {
        try
        {
            var response = await _reservaService.Update(dto, id);
            return Ok(response);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult> Delete(long id)
    {
        try
        {
            string login = ObterEmailLogado();
            await _reservaService.Delete(id, login);
            return NoContent();
        }
        catch (UnauthorizedAccessException e) // Lançado pelo Service se não for dono/admin
        {
            return Forbid(e.Message);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<ReservaResponseDTO>> FindById(long id)
    {
        try
        {
            var response = await _reservaService.FindById(id);
            if (response == null) return NotFound(new { Erro = "Reserva não encontrada." });
            return Ok(response);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("codigo/{codigo}")]
    [AllowAnonymous]
    public async Task<ActionResult<ReservaResponseDTO>> FindByCodigoConfirmacao(string codigo)
    {
        try
        {
            var response = await _reservaService.FindByCodigoConfirmacao(codigo);
            if (response == null) return NotFound(new { Erro = "Reserva não encontrada." });
            return Ok(response);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("minhas-reservas/futuras")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<List<ReservaResponseDTO>>> FindMinhasReservasFuturas()
    {
        try
        {
            long usuarioId = await GetUsuarioIdLogado();
            var response = await _reservaService.FindReservasFuturas(usuarioId);
            return Ok(response);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpGet("usuario/{usuarioId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<ReservaResponseDTO>>> FindByUsuarioId(
        long usuarioId,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var response = await _reservaService.FindByUsuarioId(usuarioId, page, size);
        return Ok(response);
    }

    [HttpGet("count/usuario/{usuarioId}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<long>> CountByUsuarioId(long usuarioId)
    {
        return Ok(await _reservaService.CountByUsuarioId(usuarioId));
    }

    [HttpGet("disponibilidade")]
    [AllowAnonymous]
    public async Task<ActionResult<List<DisponibilidadeMesaResponse>>> VerificarDisponibilidade(
        [FromQuery] string data,
        [FromQuery] int numeroPessoas)
    {
        try
        {
            if (!DateOnly.TryParse(data, out DateOnly dataConvertida))
            {
                return BadRequest(new { error = "Formato de data inválido. Use AAAA-MM-DD" });
            }

            var disponibilidade = await _reservaService.VerificarDisponibilidade(dataConvertida, numeroPessoas);
            return Ok(disponibilidade);
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("encontrar-mesa")]
    [AllowAnonymous]
    public async Task<ActionResult<MesaResponseDTO>> EncontrarMesaDisponivel(
        [FromQuery] string data,
        [FromQuery] string horario,
        [FromQuery] int numeroPessoas)
    {
        try
        {
            if (!DateOnly.TryParse(data, out DateOnly d) || !TimeOnly.TryParse(horario, out TimeOnly t))
            {
                return BadRequest(new { error = "Formatos de data ou horário inválidos." });
            }

            var dataHora = d.ToDateTime(t);
            var mesa = await _reservaService.EncontrarMesaDisponivel(dataHora, numeroPessoas);

            if (mesa != null)
            {
                return Ok(MesaResponseDTO.FromEntity(mesa));
            }

            return NotFound(new { error = "Nenhuma mesa disponível" });
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("minhas-reservas")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<List<ReservaResponseDTO>>> GetMinhasReservas()
    {
        try
        {
            string login = ObterEmailLogado();
            var reservas = await _reservaService.FindByClienteEmail(login);
            return Ok(reservas);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }
}