using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/itens-cardapio")]
public class ItemCardapioController : ControllerBase
{
    private readonly IItemCardapioService _itemService;
    private readonly IFileService _fileService;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<ItemCardapioController> _logger;

    public ItemCardapioController(
        IItemCardapioService itemService,
        IFileService fileService,
        IWebHostEnvironment env,
        ILogger<ItemCardapioController> logger)
    {
        _itemService = itemService;
        _fileService = fileService;
        _env = env;
        _logger = logger;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ItemCardapioResponseDTO>> Create([FromBody] ItemCardapioDTO dto)
    {
        var response = await _itemService.Create(dto);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ItemCardapioResponseDTO>> Update(long id, [FromBody] ItemCardapioDTO dto)
    {
        var response = await _itemService.Update(dto, id);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(long id)
    {
        await _itemService.Delete(id);
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ItemCardapioResponseDTO>> FindById(long id)
    {
        var response = await _itemService.FindById(id);
        if (response == null) return NotFound(new { Erro = "Item não encontrado." });
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<PaginacaoResponse<ItemCardapioResponseDTO>>> BuscarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var produtos = await _itemService.FindAll(page, size, sort);
        var total = await _itemService.Count();
        return Ok(new PaginacaoResponse<ItemCardapioResponseDTO>(produtos, page, size, total));
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<ItemCardapioResponseDTO>>> FindByNome(
        [FromQuery] string nome,
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 10,
        [FromQuery] string sort = "id")
    {
        var response = await _itemService.FindByNome(nome, page, pageSize, sort);
        return Ok(response);
    }

    [HttpGet("periodo/id/{idPeriodo}")]
    public async Task<ActionResult<List<ItemCardapioResponseDTO>>> FindByPeriodoId(int idPeriodo)
    {
        var response = await _itemService.FindByPeriodo((TipoPeriodo)idPeriodo);
        return Ok(response);
    }

    [HttpGet("count")]
    public async Task<ActionResult<long>> Count()
    {
        return Ok(await _itemService.Count());
    }

    [HttpGet("nome/{nome}/count")]
    public async Task<ActionResult<long>> TotalPorNome(string nome)
    {
        return Ok(await _itemService.Count(nome));
    }

    [HttpGet("periodo/{nomePeriodo}/count")]
    public async Task<ActionResult<long>> TotalPorPeriodo(string nomePeriodo, [FromQuery] double? precoMax)
    {
        return Ok(await _itemService.CountPorPeriodo(nomePeriodo, precoMax));
    }

    // Endpoint de Download de Arquivo (Download físico)
    [HttpGet("image/download/{nomeImagem}")]
    public IActionResult Download(string nomeImagem)
    {
        var filepath = Path.Combine(_env.WebRootPath, "images", "itemcardapio", nomeImagem);
        if (!System.IO.File.Exists(filepath))
        {
            return NotFound(new { Erro = "Imagem não encontrada no servidor." });
        }

        return PhysicalFile(filepath, "application/octet-stream", nomeImagem);
    }

    // Endpoint de Upload de Arquivo usando IFormFile
    [HttpPatch("image/upload")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> SalvarImagem([FromForm] long id, IFormFile imagem)
    {
        try
        {
            if (imagem == null || imagem.Length == 0)
                return BadRequest(new { Erro = "Arquivo de imagem inválido." });

            // Lê a imagem em memória para repassar ao FileService
            using var memoryStream = new MemoryStream();
            await imagem.CopyToAsync(memoryStream);
            byte[] bytes = memoryStream.ToArray();

            var novoNome = await _fileService.SalvarArquivo(bytes, imagem.FileName);
            await _itemService.SalvarImagem(id, novoNome);

            return NoContent();
        }
        catch (Exception)
        {
            return Conflict(new { Erro = "Falha ao salvar a imagem." });
        }
    }

    [HttpGet("periodos")]
    public ActionResult GetPeriodos()
    {
        var periodos = Enum.GetNames(typeof(TipoPeriodo)).ToList();
        return Ok(periodos);
    }

    [HttpGet("periodo/{nomePeriodo}")]
    public async Task<ActionResult<List<ItemCardapioResponseDTO>>> BuscarPorPeriodo(
        string nomePeriodo,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string? sort = null,
        [FromQuery] double? precoMax = null)
    {
        try
        {
            var itens = await _itemService.BuscarPorPeriodo(nomePeriodo, page, size, sort, precoMax);
            return Ok(itens);
        }
        catch (Exception e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    [HttpGet("filtros/{periodo}")]
    public async Task<ActionResult<Dictionary<string, object>>> GetFiltrosPorPeriodo(string periodo)
    {
        try
        {
            _logger.LogInformation("Buscando filtros para período: {Periodo}", periodo);
            var filtros = await _itemService.GetFiltrosPorPeriodo(periodo);

            if (!filtros.Any() || (int)filtros["quantidadeProdutos"] == 0)
            {
                _logger.LogWarning("Nenhum filtro encontrado para periodo: {Periodo}", periodo);
                return NotFound(new { Erro = "Nenhum produto encontrado para o período especificado" });
            }

            return Ok(filtros);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Erro ao buscar filtros para periodo {Periodo}", periodo);
            return BadRequest(new { Erro = e.Message });
        }
    }
}