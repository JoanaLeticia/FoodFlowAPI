using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClienteController : ControllerBase
{
    private readonly IClienteService _clienteService;
    private readonly IUsuarioService _usuarioService;
    private readonly ILogger<ClienteController> _logger;

    public ClienteController(
        IClienteService clienteService,
        IUsuarioService usuarioService,
        ILogger<ClienteController> logger)
    {
        _clienteService = clienteService;
        _usuarioService = usuarioService;
        _logger = logger;
    }

    private string ObterEmailLogado()
    {
        var email = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                 ?? User.FindFirst(ClaimTypes.Email)?.Value;

        return email ?? throw new UnauthorizedAccessException("Email não encontrado no token.");
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDTO>> Incluir([FromBody] ClienteDTO dto)
    {
        try
        {
            var retorno = await _clienteService.Create(dto);
            return StatusCode(StatusCodes.Status201Created, retorno);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult> Alterar([FromBody] ClienteDTO dto, long id)
    {
        try
        {
            await _clienteService.Update(dto, id);
            return NoContent();
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult> Apagar(long id)
    {
        try
        {
            await _clienteService.Delete(id);
            return NoContent();
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("count")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<long>> Total()
    {
        return Ok(await _clienteService.Count());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<ClienteResponseDTO>> BuscarPorId(long id)
    {
        var cliente = await _clienteService.FindById(id);
        if (cliente == null) return NotFound(new { Erro = "Cliente não encontrado" });
        return Ok(cliente);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaginacaoResponse<ClienteResponseDTO>>> BuscarTodos(
            [FromQuery] int page = 0,
            [FromQuery] int size = 10)
    {
        var clientes = await _clienteService.FindAll(page, size);
        var total = await _clienteService.Count();
        return Ok(new PaginacaoResponse<ClienteResponseDTO>(clientes, page, size, total));
    }

    [HttpGet("search/nome/{nome}")]
    public async Task<ActionResult<List<ClienteResponseDTO>>> BuscarPorNome(
        string nome,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        _logger.LogInformation("Buscando cliente pelo nome {Nome}", nome);
        var clientes = await _clienteService.FindByNome(nome, page, size, sort);
        return Ok(clientes);
    }

    [HttpPut("parcial/{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult> AlterarParcial([FromBody] ClienteUpdateDTO dto, long id)
    {
        _logger.LogInformation("Atualizando parcialmente usuario de id: {Id}", id);
        try
        {
            await _clienteService.UpdatePartial(dto, id);
            return NoContent();
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpPatch("updateSenha/{novaSenha}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult> UpdateSenha(
        string novaSenha,
        [FromHeader(Name = "Senha-Atual")] string senhaAtual)
    {
        try
        {
            string login = ObterEmailLogado();
            await _usuarioService.UpdateSenha(login, novaSenha, senhaAtual);
            _logger.LogInformation("Senha atualizada!");
            return Ok(new { Mensagem = "Senha atualizada com sucesso" });
        }
        catch (UnauthorizedAccessException e)
        {
            return Unauthorized(new { Erro = e.Message });
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = "Erro ao atualizar senha: " + e.Message });
        }
    }

    [HttpGet("meus-enderecos")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<List<EnderecoResponseDTO>>> GetMeusEnderecos()
    {
        try
        {
            string login = ObterEmailLogado();
            var enderecos = await _clienteService.FindEnderecosByEmail(login);
            return Ok(enderecos);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("meu-perfil")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<ClienteResponseDTO>> GetMeuPerfil()
    {
        try
        {
            string email = ObterEmailLogado();
            var usuario = await _usuarioService.FindByEmail(email);
            
            if (usuario == null) return NotFound(new { Erro = "Usuário não encontrado." });

            var cliente = await _clienteService.FindById(usuario.Id);
            
            if (cliente == null) return NotFound(new { Erro = "Cliente não encontrado." });

            return Ok(cliente);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }
}