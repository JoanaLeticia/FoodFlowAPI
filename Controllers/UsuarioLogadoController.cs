using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/usuariologado")]
[Authorize(Roles = "Cliente,Admin")] // Restringe o acesso aos perfis Cliente e Admin
public class UsuarioLogadoController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;
    private readonly IPedidoService _pedidoService;
    private readonly ILogger<UsuarioLogadoController> _logger;

    public UsuarioLogadoController(
        IUsuarioService usuarioService,
        IPedidoService pedidoService,
        ILogger<UsuarioLogadoController> logger)
    {
        _usuarioService = usuarioService;
        _pedidoService = pedidoService;
        _logger = logger;
    }

    // Método auxiliar para pegar o email (Subject) que guardámos no Token JWT
    private string ObterEmailLogado()
    {
        // Procura no padrão traduzido do .NET ou no formato original do JWT
        var email = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                 ?? User.FindFirst(ClaimTypes.Email)?.Value;

        return email ?? throw new UnauthorizedAccessException("Email não encontrado no token.");
    }

    [HttpGet]
    public async Task<ActionResult<UsuarioResponseDTO>> GetUsuario()
    {
        try
        {
            string login = ObterEmailLogado();
            _logger.LogInformation("Login obtido: {Login}", login);
            _logger.LogInformation("Obtendo o login pelo token jwt e retornando...");

            var usuario = await _usuarioService.FindByEmail(login);
            if (usuario == null) return NotFound(new { Erro = "Usuário não encontrado." });

            return Ok(usuario);
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = "Erro ao retornar informações do usuário logado: " + e.Message });
        }
    }

    [HttpPatch("updateNome/{nome}")]
    public async Task<ActionResult> UpdateNome(string nome)
    {
        try
        {
            string login = ObterEmailLogado();
            await _usuarioService.UpdateNome(login, nome);

            _logger.LogInformation("Nome atualizado!");
            return Ok(new { Mensagem = "Informações do usuário atualizadas com sucesso" });
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = "Erro ao atualizar informações do usuário: " + e.Message });
        }
    }

    [HttpPatch("updateSenha/{novaSenha}")]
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
        catch (UnauthorizedAccessException e) // Lançado pelo UsuarioService quando a senha atual não bate
        {
            return Unauthorized(new { Erro = e.Message });
        }
        catch (Exception e)
        {
            return BadRequest(new { Erro = "Erro ao atualizar senha: " + e.Message });
        }
    }

    [HttpGet("PedidosDoUsuario")]
    public async Task<ActionResult<List<PedidoResponseDTO>>> GetPedidosUsuario()
    {
        try
        {
            string login = ObterEmailLogado();
            _logger.LogInformation("Retornando pedidos do usuário: {Login}", login);

            var pedidos = await _pedidoService.PedidosUsuarioLogado(login);
            return Ok(pedidos);
        }
        catch (Exception)
        {
            _logger.LogError("Erro ao buscar pedidos ou usuário não encontrado.");
            return NotFound(new { Erro = "Usuário não é cliente ou não foi encontrado." });
        }
    }
}