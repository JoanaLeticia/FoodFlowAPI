using FoodFlowApi.DTOs;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = "Admin")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuarioController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<ActionResult<PaginacaoResponse<UsuarioResponseDTO>>> BuscarTodos(
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var usuarios = await _usuarioService.FindAll(page, size, sort);
        var total = await _usuarioService.Count();

        return Ok(new PaginacaoResponse<UsuarioResponseDTO>(usuarios, page, size, total));
    }

    [HttpGet("/search/nome/{nome}")]
    public async Task<ActionResult<PaginacaoResponse<UsuarioResponseDTO>>> BuscarPorNome(
        string nome,
        [FromQuery] int page = 0,
        [FromQuery] int size = 10,
        [FromQuery] string sort = "id")
    {
        var usuarios = await _usuarioService.FindByNome(nome, page, size, sort);
        var total = await _usuarioService.Count(nome);

        return Ok(new PaginacaoResponse<UsuarioResponseDTO>(usuarios, page, size, total));
    }

    [HttpGet("nome/{nome}/count")]
    public async Task<ActionResult<long>> TotalPorNome(string nome)
    {
        return Ok(await _usuarioService.Count(nome));
    }

    [HttpGet("count")]
    public async Task<ActionResult<long>> Total()
    {
        return Ok(await _usuarioService.Count());
    }
}