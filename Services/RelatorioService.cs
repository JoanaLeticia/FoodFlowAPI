using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodFlowApi.Services;

public class RelatorioService : IRelatorioService
{
    private readonly AppDbContext _context;

    public RelatorioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<FaturamentoPorTipoAtendimentoDTO>> GetFaturamentoPorTipoAtendimento(DateOnly inicio, DateOnly fim)
    {
        var dataInicio = inicio.ToDateTime(TimeOnly.MinValue);
        var dataFim = fim.ToDateTime(TimeOnly.MaxValue);

        var resultados = await _context.Pedidos
            .Include(p => p.Atendimento)
            .Where(p => p.DataPedido >= dataInicio && p.DataPedido <= dataFim)
            // Se a propriedade na Model Atendimento for 'Tipo', altere aqui:
            .GroupBy(p => p.Atendimento.Tipo)
            .Select(g => new FaturamentoPorTipoAtendimentoDTO(
                // g.Key aqui representa o valor do discriminador/tipo
                Enum.Parse<TipoAtendimento>(g.Key.ToString()),
                g.Sum(p => p.ValorTotal),
                g.LongCount()
            ))
            .ToListAsync();

        return resultados;
    }

    public async Task<List<ItemMaisVendidoDTO>> GetItensMaisVendidos(DateOnly inicio, DateOnly fim, int limit)
    {
        var dataInicio = inicio.ToDateTime(TimeOnly.MinValue);
        var dataFim = fim.ToDateTime(TimeOnly.MaxValue);

        var resultados = await _context.Pedidos
            .Where(p => p.DataPedido >= dataInicio && p.DataPedido <= dataFim)
            .SelectMany(p => p.Itens)
            .GroupBy(i => i.Nome)
            .Select(g => new ItemMaisVendidoDTO(
                g.Key,
                g.LongCount(),
                g.Sum(i => i.PrecoBase)
            ))
            .OrderByDescending(x => x.QuantidadeVendida)
            .Take(limit)
            .ToListAsync();

        return resultados;
    }

    public async Task<List<ItemMaisVendidoDTO>> GetItensMaisVendidosComSugestao(DateOnly inicio, DateOnly fim, int limit)
    {
        return await GetItensMaisVendidos(inicio, fim, limit);
    }

    public async Task<List<ItemMaisVendidoDTO>> GetItensMaisVendidosSemSugestao(DateOnly inicio, DateOnly fim, int limit)
    {
        return await GetItensMaisVendidos(inicio, fim, limit);
    }
}