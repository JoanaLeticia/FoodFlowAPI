using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/telefones")]
public class TelefoneController : ControllerBase
{
    private readonly ITelefoneService _telefoneService;
    private readonly IUsuarioService _usuarioService;
    private readonly ILogger<TelefoneController> _logger;

    public TelefoneController(
        ITelefoneService telefoneService,
        IUsuarioService usuarioService,
        ILogger<TelefoneController> logger)
    {
        _telefoneService = telefoneService;
        _usuarioService = usuarioService;
        _logger = logger;
    }

    private async Task<bool> IsAdminOrOwner(long clienteId)
    {
        if (User.IsInRole("Admin")) return true;

        var email = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (string.IsNullOrEmpty(email)) return false;

        var usuario = await _usuarioService.FindByEmail(email);
        return usuario != null && usuario.Id == clienteId;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaginacaoResponse<TelefoneResponseDTO>>> BuscarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var telefones = await _telefoneService.FindAll(page, size, sort);
        var total = await _telefoneService.Count();
        return Ok(new PaginacaoResponse<TelefoneResponseDTO>(telefones, page, size, total));
    }

    [HttpGet("search/numero/{numero}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaginacaoResponse<TelefoneResponseDTO>>> BuscarPorNumero(
        string numero,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var telefones = await _telefoneService.FindByNumero(numero, page, size, sort);
        var total = await _telefoneService.Count(numero);
        return Ok(new PaginacaoResponse<TelefoneResponseDTO>(telefones, page, size, total));
    }

    [HttpGet("numero/{numero}/count")]
    public async Task<ActionResult<long>> TotalPorNumero(string numero)
    {
        return Ok(await _telefoneService.Count(numero));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<TelefoneResponseDTO>> BuscarPorId(long id)
    {
        var telefone = await _telefoneService.FindById(id);
        if (telefone == null) return NotFound(new { Erro = "Telefone não encontrado." });

        if (telefone.ClienteId == null || !await IsAdminOrOwner(telefone.ClienteId.Value))
            return Forbid();

        return Ok(telefone);
    }

    [HttpPost]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<TelefoneResponseDTO>> Incluir([FromBody] TelefoneDTO dto)
    {
        try
        {
            if (dto.IdCliente == null)
                return BadRequest(new { Erro = "O ID do cliente é obrigatório." });

            if (!await IsAdminOrOwner(dto.IdCliente.Value))
                return Forbid();

            var retorno = await _telefoneService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, retorno);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult> Alterar([FromBody] TelefoneDTO dto, long id)
    {
        try
        {
            var telefone = await _telefoneService.FindById(id);
            if (telefone == null) return NotFound(new { Erro = "Telefone não encontrado." });

            if (telefone.ClienteId == null || !await IsAdminOrOwner(telefone.ClienteId.Value))
                return Forbid();

            await _telefoneService.Update(dto, id);
            return NoContent();
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult> Apagar(long id)
    {
        try
        {
            var telefone = await _telefoneService.FindById(id);
            if (telefone == null) return NotFound(new { Erro = "Telefone não encontrado." });

            if (telefone.ClienteId == null || !await IsAdminOrOwner(telefone.ClienteId.Value))
                return Forbid();

            await _telefoneService.Delete(id);
            return NoContent();
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpGet("count")]
    public async Task<ActionResult<long>> Total()
    {
        return Ok(await _telefoneService.Count());
    }
}