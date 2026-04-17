using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/estados")]
public class EstadoController : ControllerBase
{
    private readonly IEstadoService _estadoService;

    public EstadoController(IEstadoService estadoService)
    {
        _estadoService = estadoService;
    }

    [HttpGet]
    public async Task<ActionResult<PaginacaoResponse<EstadoResponseDTO>>> BuscarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var estados = await _estadoService.FindAll(page, size);
        var total = await _estadoService.Count();
        return Ok(new PaginacaoResponse<EstadoResponseDTO>(estados, page, size, total));
    }

    [HttpGet("search/nome/{nome}")]
    public async Task<ActionResult<List<EstadoResponseDTO>>> BuscarPorNome(
        string nome,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var estados = await _estadoService.FindByNome(nome, page, size, sort);
        return Ok(estados);
    }

    [HttpGet("nome/{nome}/count")]
    public async Task<ActionResult<long>> TotalPorNome(string nome)
    {
        return Ok(await _estadoService.Count(nome));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EstadoResponseDTO>> BuscarPorId(long id)
    {
        var estado = await _estadoService.FindById(id);
        if (estado == null) return NotFound(new { Erro = "Estado não encontrado." });
        return Ok(estado);
    }

    [HttpGet("sigla/{sigla}")]
    public async Task<ActionResult<EstadoResponseDTO>> BuscarPorSigla(string sigla)
    {
        var estado = await _estadoService.FindBySigla(sigla);
        if (estado == null) return NotFound(new { Erro = "Estado não encontrado." });
        return Ok(estado);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EstadoResponseDTO>> Incluir([FromBody] EstadoDTO dto)
    {
        try
        {
            var retorno = await _estadoService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, retorno);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Alterar([FromBody] EstadoDTO dto, long id)
    {
        try
        {
            var estado = await _estadoService.FindById(id);
            if (estado == null) return NotFound(new { Erro = "Estado não encontrado." });

            await _estadoService.Update(dto, id);
            return NoContent();
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Apagar(long id)
    {
        try
        {
            var estado = await _estadoService.FindById(id);
            if (estado == null) return NotFound(new { Erro = "Estado não encontrado." });

            await _estadoService.Delete(id);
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
        return Ok(await _estadoService.Count());
    }
}