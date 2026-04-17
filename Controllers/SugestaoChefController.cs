using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/sugestoes-chef")]
public class SugestaoChefController : ControllerBase
{
    private readonly ISugestaoChefService _sugestaoService;

    public SugestaoChefController(ISugestaoChefService sugestaoService)
    {
        _sugestaoService = sugestaoService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SugestaoChefResponseDTO>> Create([FromBody] SugestaoChefDTO dto)
    {
        try
        {
            var response = await _sugestaoService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SugestaoChefResponseDTO>> Update(long id, [FromBody] SugestaoChefDTO dto)
    {
        try
        {
            var response = await _sugestaoService.Update(dto, id);
            return Ok(response);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(long id)
    {
        try
        {
            await _sugestaoService.Delete(id);
            return NoContent();
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SugestaoChefResponseDTO>> FindById(long id)
    {
        var response = await _sugestaoService.FindById(id);
        if (response == null) return NotFound(new { Erro = "Sugestão não encontrada." });
        
        return Ok(response);
    }

    [HttpGet("ativa")]
    public async Task<ActionResult<SugestaoChefResponseDTO>> FindSugestaoAtiva()
    {
        var response = await _sugestaoService.FindSugestaoAtiva();
        if (response == null)
        {
            return NotFound(new { Erro = "Não há sugestão do chef para hoje." });
        }
        return Ok(response);
    }

    [HttpGet("data/{data}")]
    public async Task<ActionResult<SugestaoChefResponseDTO>> FindByData(string data)
    {
        // Converte a string de data que vem da URL para DateOnly
        if (!DateOnly.TryParse(data, out DateOnly dataConvertida))
        {
            return BadRequest(new { Erro = "Formato de data inválido. Use o formato AAAA-MM-DD." });
        }

        var response = await _sugestaoService.FindByData(dataConvertida);
        if (response == null)
        {
            return NotFound(new { Erro = $"Não há sugestão para a data {data}" });
        }
        return Ok(response);
    }

    [HttpDelete("antigas/{diasAtras}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeletarSugestoesAntigas(int diasAtras)
    {
        try
        {
            await _sugestaoService.DeletarSugestoesAntigas(diasAtras);
            return NoContent();
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { Erro = e.Message });
        }
    }
}