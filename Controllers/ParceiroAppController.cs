using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/parceiros")]
public class ParceiroAppController : ControllerBase
{
    private readonly IParceiroAppService _parceiroService;

    public ParceiroAppController(IParceiroAppService parceiroService)
    {
        _parceiroService = parceiroService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ParceiroAppResponseDTO>> Create([FromBody] ParceiroAppDTO dto)
    {
        try
        {
            var response = await _parceiroService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ParceiroAppResponseDTO>> Update(long id, [FromBody] ParceiroAppDTO dto)
    {
        try
        {
            var response = await _parceiroService.Update(dto, id);
            return Ok(response);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(long id)
    {
        try
        {
            await _parceiroService.Delete(id);
            return NoContent();
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ParceiroAppResponseDTO>> FindById(long id)
    {
        var response = await _parceiroService.FindById(id);
        if (response == null) return NotFound(new { Erro = "Parceiro não encontrado." });
        
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ParceiroAppResponseDTO>>> FindAll(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string? sort = null)
    {
        var response = await _parceiroService.FindAll(page, size, sort);
        return Ok(response);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<ParceiroAppResponseDTO>>> FindByNome(
        [FromQuery] string nome,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string? sort = null)
    {
        var response = await _parceiroService.FindByNome(nome, page, size, sort);
        return Ok(response);
    }

    [HttpGet("count")]
    public async Task<ActionResult<long>> Count([FromQuery] string? nome)
    {
        long count = !string.IsNullOrWhiteSpace(nome) 
            ? await _parceiroService.Count(nome) 
            : await _parceiroService.Count();
            
        return Ok(count);
    }
}