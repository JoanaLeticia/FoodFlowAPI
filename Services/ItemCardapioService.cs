using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class ItemCardapioService : IItemCardapioService
{
    private readonly AppDbContext _context;
    private readonly ISugestaoChefService _sugestaoService;

    public ItemCardapioService(AppDbContext context, ISugestaoChefService sugestaoService)
    {
        _context = context;
        _sugestaoService = sugestaoService;
    }

    public async Task<ItemCardapioResponseDTO> Create(ItemCardapioDTO dto)
    {
        var item = new ItemCardapio
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            PrecoBase = dto.PrecoBase,
            Periodo = ((TipoPeriodo)dto.IdPeriodo).ToString()
        };

        _context.ItensCardapio.Add(item);
        await _context.SaveChangesAsync();
        return (await EnrichWithSugestao(new List<ItemCardapio> { item })).First();
    }

    public async Task<ItemCardapioResponseDTO> Update(ItemCardapioDTO dto, long id)
    {
        var item = await _context.ItensCardapio.FindAsync(id);
        if (item == null) throw new Exception($"Item com ID {id} não encontrado.");

        item.Nome = dto.Nome;
        item.Descricao = dto.Descricao;
        item.PrecoBase = dto.PrecoBase;
        item.Periodo = ((TipoPeriodo)dto.IdPeriodo).ToString();

        await _context.SaveChangesAsync();
        return (await EnrichWithSugestao(new List<ItemCardapio> { item })).First();
    }

    public async Task<ItemCardapioResponseDTO?> FindById(long id)
    {
        var item = await _context.ItensCardapio.FindAsync(id);
        if (item == null) return null;
        return (await EnrichWithSugestao(new List<ItemCardapio> { item })).First();
    }

    public async Task<List<ItemCardapioResponseDTO>> BuscarPorPeriodo(string nomePeriodo, int page, int size, string? sort, double? precoMax)
    {
        TipoPeriodo periodo = ObterPeriodo(nomePeriodo);
        var query = _context.ItensCardapio.Where(i => i.Periodo == periodo.ToString());

        if (precoMax.HasValue)
            query = query.Where(i => i.PrecoBase <= (decimal)precoMax.Value);

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(i => i.Nome);

        var itens = await query.Skip(page * size).Take(size).ToListAsync();
        return await EnrichWithSugestao(itens);
    }

    private async Task<List<ItemCardapioResponseDTO>> EnrichWithSugestao(List<ItemCardapio> itemList)
    {
        var sugestaoAtiva = await _sugestaoService.FindSugestaoAtiva();
        
        return itemList.Select(item => {
            bool isSugestao = (sugestaoAtiva != null) && 
                (item.Id == sugestaoAtiva.ItemAlmoco?.Id || item.Id == sugestaoAtiva.ItemJantar?.Id);
            
            return ItemCardapioResponseDTO.FromEntity(item, isSugestao)!;
        }).ToList();
    }

    private TipoPeriodo ObterPeriodo(string nomePeriodo)
    {
        if (int.TryParse(nomePeriodo, out int id)) return (TipoPeriodo)id;
        return Enum.Parse<TipoPeriodo>(nomePeriodo.ToUpper());
    }

    public async Task Delete(long id)
    {
        var item = await _context.ItensCardapio.FindAsync(id);
        if (item != null)
        {
            _context.ItensCardapio.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<long> Count() => await _context.ItensCardapio.LongCountAsync();

    public async Task<Dictionary<string, object>> GetFiltrosPorPeriodo(string nomePeriodo)
    {
        var periodo = ObterPeriodo(nomePeriodo).ToString();
        var faixasPreco = await _context.ItensCardapio
            .Where(i => i.Periodo == periodo)
            .Select(i => (double)i.PrecoBase)
            .Distinct()
            .ToListAsync();

        return new Dictionary<string, object>
        {
            { "faixasPreco", faixasPreco },
            { "quantidadeProdutos", await _context.ItensCardapio.CountAsync(i => i.Periodo == periodo) }
        };
    }

    public async Task<ItemCardapioResponseDTO> SalvarImagem(long id, string nomeImagem)
    {
        var item = await _context.ItensCardapio.FindAsync(id);
        if (item == null) throw new Exception("Item não encontrado");
        item.NomeImagem = nomeImagem;
        await _context.SaveChangesAsync();
        return (await EnrichWithSugestao(new List<ItemCardapio> { item })).First();
    }

    public async Task<List<ItemCardapioResponseDTO>> FindAll(int page, int pageSize, string? sort)
    {
        var query = _context.ItensCardapio.AsQueryable();
        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(i => i.Id);
        var itens = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
        return await EnrichWithSugestao(itens);
    }

    public Task<List<ItemCardapioResponseDTO>> FindByPeriodo(TipoPeriodo periodo)
    {
        throw new NotImplementedException();
    }

    public Task<List<ItemCardapioResponseDTO>> FindByNome(string nome, int page, int pageSize, string? sort)
    {
        throw new NotImplementedException();
    }

    public Task<long> Count(string nome)
    {
        throw new NotImplementedException();
    }

    public Task<long> CountPorPeriodo(string nomePeriodo, double? precoMax)
    {
        throw new NotImplementedException();
    }
}