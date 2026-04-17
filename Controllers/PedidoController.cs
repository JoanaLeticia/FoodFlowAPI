using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidoController : ControllerBase
{
    private readonly IPedidoService _pedidoService;
    private readonly IUsuarioService _usuarioService;
    private readonly ILogger<PedidoController> _logger;

    public PedidoController(
        IPedidoService pedidoService,
        IUsuarioService usuarioService,
        ILogger<PedidoController> logger)
    {
        _pedidoService = pedidoService;
        _usuarioService = usuarioService;
        _logger = logger;
    }

    private string ObterEmailLogado()
    {
        // Procura no padrão traduzido do .NET ou no formato original do JWT
        var email = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                 ?? User.FindFirst(ClaimTypes.Email)?.Value;

        return email ?? throw new UnauthorizedAccessException("Email não encontrado no token.");
    }

    private async Task<bool> IsAdminOrOwnerCliente(long clienteId)
    {
        if (User.IsInRole("Admin")) return true;
        var email = ObterEmailLogado();
        var usuario = await _usuarioService.FindByEmail(email);
        return usuario != null && usuario.Id == clienteId;
    }

    private async Task<bool> IsAdminOrOwnerPedido(long pedidoId)
    {
        if (User.IsInRole("Admin")) return true;
        var email = ObterEmailLogado();
        var pedido = await _pedidoService.FindById(pedidoId);
        return pedido != null && pedido.EmailCliente == email;
    }

    [HttpPost]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<PedidoResponseDTO>> Incluir([FromBody] PedidoDTO dto)
    {
        try
        {
            string email = ObterEmailLogado();
            _logger.LogInformation("Recuperando o identificador do usuário do token: {Email}", email);

            var retorno = await _pedidoService.Create(dto, email);
            return StatusCode(StatusCodes.Status201Created, retorno);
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
            await _pedidoService.Delete(id);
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
        return Ok(await _pedidoService.Count());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<PedidoResponseDTO>> BuscarPorId(long id)
    {
        try
        {
            if (!await IsAdminOrOwnerPedido(id))
            {
                return Forbid();
            }

            var pedido = await _pedidoService.FindById(id);
            if (pedido == null) return NotFound(new { Erro = "Pedido não encontrado" });

            return Ok(pedido);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaginacaoResponse<PedidoResponseDTO>>> BuscarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var pedidos = await _pedidoService.FindAll(page, size, sort);
        var total = await _pedidoService.Count();
        return Ok(new PaginacaoResponse<PedidoResponseDTO>(pedidos, page, size, total));
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> AtualizarStatus(long id, [FromQuery] StatusPedido status)
    {
        try
        {
            await _pedidoService.UpdateStatus(id, status);
            return Ok(new { Mensagem = "Status do pedido atualizado" });
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = e.Message });
        }
    }

    [HttpGet("status/{status}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PaginacaoResponse<PedidoResponseDTO>>> BuscarPorStatus(
        StatusPedido status,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var pedidos = await _pedidoService.FindByStatus(status, page, size, sort);
        var total = await _pedidoService.CountByStatus(status);
        return Ok(new PaginacaoResponse<PedidoResponseDTO>(pedidos, page, size, total));
    }

    [HttpGet("ultimo-pedido")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<PedidoResponseDTO>> BuscarUltimoPedido()
    {
        try
        {
            string email = ObterEmailLogado();
            _logger.LogInformation("Buscando último pedido para o usuário: {Email}", email);

            var ultimoPedido = await _pedidoService.FindLastByUser(email);
            return Ok(ultimoPedido);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("cliente/{clienteId}")]
    [Authorize(Roles = "Cliente,Admin")]
    public async Task<ActionResult<List<PedidoResponseDTO>>> BuscarPedidosPorClienteId(
        long clienteId,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10)
    {
        try
        {
            if (!await IsAdminOrOwnerCliente(clienteId))
            {
                return Forbid();
            }

            var pedidos = await _pedidoService.FindByClienteId(clienteId, page, size);
            return Ok(pedidos);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }

    [HttpGet("meus-pedidos")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<List<PedidoResponseDTO>>> GetMeusPedidos()
    {
        try
        {
            string email = ObterEmailLogado();
            var pedidos = await _pedidoService.FindByClienteEmail(email);
            return Ok(pedidos);
        }
        catch (Exception e)
        {
            return NotFound(new { Erro = e.Message });
        }
    }
}