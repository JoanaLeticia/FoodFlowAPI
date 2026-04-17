using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/municipios")]
public class MunicipioController : ControllerBase
{
    private readonly IMunicipioService _municipioService;
    private readonly AppDbContext _context; // Injetado para validação do Delete
    private readonly ILogger<MunicipioController> _logger;

    public MunicipioController(
        IMunicipioService municipioService,
        AppDbContext context,
        ILogger<MunicipioController> logger)
    {
        _municipioService = municipioService;
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PaginacaoResponse<MunicipioResponseDTO>>> BuscarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        var municipios = await _municipioService.FindAll(page, size);
        var total = await _municipioService.Count();
        return Ok(new PaginacaoResponse<MunicipioResponseDTO>(municipios, page, size, total));
    }

    [HttpGet("search/nome/{nome}")]
    public async Task<ActionResult<List<MunicipioResponseDTO>>> BuscarPorNome(
        string nome,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var municipios = await _municipioService.FindByNome(nome, page, size, sort);
        return Ok(municipios);
    }

    [HttpGet("nome/{nome}/count")]
    public async Task<ActionResult<long>> TotalPorNome(string nome)
    {
        return Ok(await _municipioService.Count(nome));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MunicipioResponseDTO>> BuscarPorId(long id)
    {
        var municipio = await _municipioService.FindById(id);
        if (municipio == null) return NotFound(new { Erro = "Município não encontrado." });
        return Ok(municipio);
    }

    [HttpGet("estados/{idEstado}")]
    public async Task<ActionResult<PaginacaoResponse<MunicipioResponseDTO>>> BuscarPorEstado(
        long idEstado,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var municipios = await _municipioService.FindByEstado(idEstado, page, size, sort);
        return Ok(new PaginacaoResponse<MunicipioResponseDTO>(municipios, page, size, municipios.Count));
    }

    [HttpGet("estados/estado/{idEstado}")]
    public async Task<ActionResult<List<MunicipioResponseDTO>>> BuscarPorEstado(long idEstado)
    {
        var municipios = await _municipioService.FindByEstado(idEstado);
        return Ok(municipios);
    }

    [HttpGet("estados")]
    public async Task<ActionResult<List<Estado>>> BuscarEstados()
    {
        var estados = await _municipioService.GetEstados();
        return Ok(estados);
    }

    [HttpPost]
    public async Task<ActionResult<MunicipioResponseDTO>> Incluir([FromBody] MunicipioDTO dto)
    {
        try
        {
            var retorno = await _municipioService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, retorno);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Alterar([FromBody] MunicipioDTO dto, long id)
    {
        try
        {
            var municipio = await _municipioService.FindById(id);
            if (municipio == null) return NotFound(new { Erro = "Município não encontrado." });

            await _municipioService.Update(dto, id);
            return NoContent();
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Apagar(long id)
    {
        try
        {
            var municipio = await _municipioService.FindById(id);
            if (municipio == null)
                return NotFound(new { Erro = "Município não encontrado." });

            // Validação de Endereços vinculados utilizando o AppDbContext
            var countEnderecos = await _context.Enderecos.CountAsync(e => e.MunicipioId == id);
            if (countEnderecos > 0)
            {
                return Conflict(new { Erro = $"Não é possível excluir o município pois ele está vinculado a {countEnderecos} endereço(s)." });
            }

            await _municipioService.Delete(id);
            return NoContent();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Erro ao excluir município");
            return StatusCode(StatusCodes.Status500InternalServerError, new { Erro = "Ocorreu um erro inesperado ao excluir o município." });
        }
    }

    [HttpGet("count")]
    public async Task<ActionResult<long>> Total()
    {
        return Ok(await _municipioService.Count());
    }

    [HttpGet("search/nomesimple/{nome}")]
    public async Task<ActionResult<List<MunicipioResponseDTO>>> BuscarPorNomeSemPaginacao(string nome)
    {
        var municipios = await _municipioService.FindByNome(nome);
        return Ok(municipios);
    }
}