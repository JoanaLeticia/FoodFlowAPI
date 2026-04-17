using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/enderecos")]
public class EnderecoController : ControllerBase
{
    private readonly IEnderecoService _enderecoService;
    private readonly IUsuarioService _usuarioService;
    private readonly ILogger<EnderecoController> _logger;

    public EnderecoController(
        IEnderecoService enderecoService,
        IUsuarioService usuarioService,
        ILogger<EnderecoController> logger)
    {
        _enderecoService = enderecoService;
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
    public async Task<ActionResult<PaginacaoResponse<EnderecoResponseDTO>>> BuscarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var enderecos = await _enderecoService.FindAll(page, size, sort);
        var total = await _enderecoService.Count();
        return Ok(new PaginacaoResponse<EnderecoResponseDTO>(enderecos, page, size, total));
    }

    [HttpGet("search/logradouro/{logradouro}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaginacaoResponse<EnderecoResponseDTO>>> BuscarPorLogradouro(
        string logradouro,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var enderecos = await _enderecoService.FindByLogradouro(logradouro, page, size, sort);
        var total = await _enderecoService.Count(logradouro);
        return Ok(new PaginacaoResponse<EnderecoResponseDTO>(enderecos, page, size, total));
    }

    [HttpGet("municipio/{idMunicipio}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaginacaoResponse<EnderecoResponseDTO>>> BuscarPorMunicipio(
        long idMunicipio,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var enderecos = await _enderecoService.FindByMunicipio(idMunicipio, page, size, sort);
        return Ok(new PaginacaoResponse<EnderecoResponseDTO>(enderecos, page, size, enderecos.Count));
    }

    [HttpGet("bairro/{bairro}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaginacaoResponse<EnderecoResponseDTO>>> BuscarPorBairro(
        string bairro,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var enderecos = await _enderecoService.FindByBairro(bairro, page, size, sort);
        var total = await _enderecoService.CountByBairro(bairro);
        return Ok(new PaginacaoResponse<EnderecoResponseDTO>(enderecos, page, size, total));
    }

    [HttpGet("logradouro/{logradouro}/count")]
    public async Task<ActionResult<long>> TotalPorLogradouro(string logradouro)
    {
        // Correção efetuada: no Java retornava a lista, agora retorna corretamente o Count
        return Ok(await _enderecoService.Count(logradouro));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<EnderecoResponseDTO>> BuscarPorId(long id)
    {
        var endereco = await _enderecoService.FindById(id);
        if (endereco == null) return NotFound(new { Erro = "Endereço não encontrado." });

        if (endereco.ClienteId == null || !await IsAdminOrOwner(endereco.ClienteId.Value))
            return Forbid();

        return Ok(endereco);
    }

    [HttpPost]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<EnderecoResponseDTO>> Incluir([FromBody] EnderecoDTO dto)
    {
        try
        {
            // 1. Verificamos se o ID foi realmente enviado na requisição
            if (dto.IdCliente == null)
                return BadRequest(new { Erro = "O ID do cliente é obrigatório." });

            if (!await IsAdminOrOwner(dto.IdCliente.Value))
                return Forbid();

            var retorno = await _enderecoService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, retorno);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<EnderecoResponseDTO>> Alterar([FromBody] EnderecoDTO dto, long id)
    {
        try
        {
            var endereco = await _enderecoService.FindById(id);
            if (endereco == null) return NotFound(new { Erro = "Endereço não encontrado." });

            if (endereco.ClienteId == null || !await IsAdminOrOwner(endereco.ClienteId.Value))
                return Forbid();

            var atualizado = await _enderecoService.Update(dto, id);
            return Ok(atualizado);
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
            var endereco = await _enderecoService.FindById(id);
            if (endereco == null) return NotFound(new { Erro = "Endereço não encontrado." });

            if (endereco.ClienteId == null || !await IsAdminOrOwner(endereco.ClienteId.Value))
                return Forbid();

            await _enderecoService.Delete(id);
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
        return Ok(await _enderecoService.Count());
    }

    [HttpGet("cliente/{clienteId}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<List<EnderecoResponseDTO>>> BuscarPorClienteId(long clienteId)
    {
        if (!await IsAdminOrOwner(clienteId))
            return Forbid();

        var enderecos = await _enderecoService.FindByClienteId(clienteId);
        return Ok(enderecos);
    }
}