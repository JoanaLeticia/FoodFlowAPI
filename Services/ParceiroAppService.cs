using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class ParceiroAppService : IParceiroAppService
{
    private readonly AppDbContext _context;

    public ParceiroAppService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ParceiroAppResponseDTO> Create(ParceiroAppDTO dto)
    {
        var parceiro = new ParceiroApp
        {
            Nome = dto.Nome,
            PercentualComissao = dto.PercentualComissao,
            TaxaFixa = dto.TaxaFixa
        };

        _context.ParceirosApp.Add(parceiro);
        await _context.SaveChangesAsync();

        return ParceiroAppResponseDTO.FromEntity(parceiro)!;
    }

    public async Task<ParceiroAppResponseDTO> Update(ParceiroAppDTO dto, long id)
    {
        var parceiro = await _context.ParceirosApp.FindAsync(id);
        
        if (parceiro == null)
            throw new Exception($"Parceiro com ID {id} não encontrado.");

        parceiro.Nome = dto.Nome;
        parceiro.PercentualComissao = dto.PercentualComissao;
        parceiro.TaxaFixa = dto.TaxaFixa;

        await _context.SaveChangesAsync();
        return ParceiroAppResponseDTO.FromEntity(parceiro)!;
    }

    public async Task Delete(long id)
    {
        var parceiro = await _context.ParceirosApp.FindAsync(id);
        if (parceiro != null)
        {
            _context.ParceirosApp.Remove(parceiro);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<ParceiroAppResponseDTO?> FindById(long id)
    {
        var parceiro = await _context.ParceirosApp.FindAsync(id);
        return ParceiroAppResponseDTO.FromEntity(parceiro);
    }

    public async Task<List<ParceiroAppResponseDTO>> FindAll(int page, int pageSize, string? sort)
    {
        var query = _context.ParceirosApp.AsQueryable();

        // Ordenação dinâmica usando a string recebida (ex: "nome desc")
        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(p => p.Id);

        var lista = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return lista.Select(p => ParceiroAppResponseDTO.FromEntity(p)!).ToList();
    }

    public async Task<List<ParceiroAppResponseDTO>> FindByNome(string nome, int page, int pageSize, string? sort)
    {
        var query = _context.ParceirosApp
            .Where(p => p.Nome.ToLower().Contains(nome.ToLower()));

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(p => p.Id);

        var lista = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return lista.Select(p => ParceiroAppResponseDTO.FromEntity(p)!).ToList();
    }

    public async Task<long> Count() => await _context.ParceirosApp.LongCountAsync();

    public async Task<long> Count(string nome) => 
        await _context.ParceirosApp.LongCountAsync(p => p.Nome.ToLower().Contains(nome.ToLower()));
}