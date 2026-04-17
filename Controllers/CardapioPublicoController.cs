using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using FoodFlowApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodFlowApi.Controllers;

[ApiController]
[Route("api/cardapio")]
public class CardapioPublicoController : ControllerBase
{
    private readonly IItemCardapioService _itemService;
    private readonly ISugestaoChefService _sugestaoService;

    public CardapioPublicoController(
        IItemCardapioService itemService,
        ISugestaoChefService sugestaoService)
    {
        _itemService = itemService;
        _sugestaoService = sugestaoService;
    }

    [HttpGet("completo")]
    public async Task<ActionResult> GetCardapioCompleto()
    {
        var itensAlmoco = await _itemService.FindByPeriodo(TipoPeriodo.ALMOCO);
        var itensJantar = await _itemService.FindByPeriodo(TipoPeriodo.JANTAR);
        var sugestao = await _sugestaoService.FindSugestaoAtiva();

        var cardapio = new
        {
            almoco = itensAlmoco,
            jantar = itensJantar,
            sugestaoChef = sugestao
        };

        return Ok(cardapio);
    }

    [HttpGet("almoco")]
    public async Task<ActionResult<List<ItemCardapioResponseDTO>>> GetCardapioAlmoco()
    {
        var itens = await _itemService.FindByPeriodo(TipoPeriodo.ALMOCO);
        return Ok(itens);
    }

    [HttpGet("jantar")]
    public async Task<ActionResult<List<ItemCardapioResponseDTO>>> GetCardapioJantar()
    {
        var itens = await _itemService.FindByPeriodo(TipoPeriodo.JANTAR);
        return Ok(itens);
    }

    [HttpGet("sugestao-chef")]
    public async Task<ActionResult<SugestaoChefResponseDTO>> GetSugestaoChef()
    {
        var sugestao = await _sugestaoService.FindSugestaoAtiva();

        if (sugestao == null)
        {
            return NotFound(new { Erro = "Não há sugestão do chef para hoje." });
        }

        return Ok(sugestao);
    }
}