using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/administradores")]
[Authorize(Roles = "Admin")]
public class AdministradorController : ControllerBase
{
    private readonly IAdministradorService _administradorService;
    private readonly ILogger<AdministradorController> _logger;

    public AdministradorController(
        IAdministradorService administradorService,
        ILogger<AdministradorController> logger)
    {
        _administradorService = administradorService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<AdministradorResponseDTO>> Incluir([FromBody] AdministradorDTO dto)
    {
        try
        {
            var retorno = await _administradorService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, retorno);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Alterar([FromBody] AdministradorDTO dto, long id)
    {
        try
        {
            await _administradorService.Update(dto, id);
            return NoContent();
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Apagar(long id)
    {
        try
        {
            await _administradorService.Delete(id);
            return NoContent();
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("count")]
    public async Task<ActionResult<long>> Total()
    {
        return Ok(await _administradorService.Count());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AdministradorResponseDTO>> BuscarPorId(long id)
    {
        var administrador = await _administradorService.FindById(id);
        if (administrador == null) return NotFound(new { Erro = "Administrador não encontrado." });

        return Ok(administrador);
    }

    [HttpGet("nome/{nome}/count")]
    public async Task<ActionResult<long>> TotalPorNome(string nome)
    {
        return Ok(await _administradorService.Count(nome));
    }

    [HttpGet]
    public async Task<ActionResult<PaginacaoResponse<AdministradorResponseDTO>>> BuscarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var admins = await _administradorService.FindAll(page, size);
        var total = await _administradorService.Count();
        return Ok(new PaginacaoResponse<AdministradorResponseDTO>(admins, page, size, total));
    }

    [HttpGet("search/nome/{nome}")]
    public async Task<ActionResult<List<AdministradorResponseDTO>>> BuscarPorNome(
        string nome,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        _logger.LogInformation("Buscando admin pelo nome {Nome}", nome);
        var admins = await _administradorService.FindByNome(nome, page, size, sort);
        return Ok(admins);
    }
}