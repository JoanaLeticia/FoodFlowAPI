using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class EstadoService : IEstadoService
{
    private readonly AppDbContext _context;

    public EstadoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<EstadoResponseDTO> Create(EstadoDTO dto)
    {
        var novoEstado = new Estado
        {
            Nome = dto.Nome,
            Sigla = dto.Sigla
        };

        _context.Estados.Add(novoEstado);
        await _context.SaveChangesAsync();

        return EstadoResponseDTO.FromEntity(novoEstado);
    }

    public async Task<EstadoResponseDTO> Update(EstadoDTO dto, long id)
    {
        var estado = await _context.Estados.FindAsync(id);
        if (estado == null) throw new Exception("Estado não encontrado");

        estado.Nome = dto.Nome;
        estado.Sigla = dto.Sigla;

        await _context.SaveChangesAsync();
        return EstadoResponseDTO.FromEntity(estado);
    }

    public async Task Delete(long id)
    {
        var estado = await _context.Estados.FindAsync(id);
        if (estado != null)
        {
            _context.Estados.Remove(estado);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<EstadoResponseDTO?> FindById(long id)
    {
        var estado = await _context.Estados.FindAsync(id);
        return estado != null ? EstadoResponseDTO.FromEntity(estado) : null;
    }

    public async Task<EstadoResponseDTO?> FindBySigla(string sigla)
    {
        var estado = await _context.Estados
            .FirstOrDefaultAsync(e => e.Sigla.ToUpper() == sigla.ToUpper());
        return estado != null ? EstadoResponseDTO.FromEntity(estado) : null;
    }

    public async Task<List<EstadoResponseDTO>> FindAll(int page, int size)
    {
        var estados = await _context.Estados
            .OrderBy(e => e.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return estados.Select(e => EstadoResponseDTO.FromEntity(e)).ToList();
    }

    public async Task<List<EstadoResponseDTO>> FindByNome(string nome, int page, int size, string? sort)
    {
        var query = _context.Estados
            .Where(e => e.Nome.ToLower().Contains(nome.ToLower()));

        // Ordenação dinâmica usando System.Linq.Dynamic.Core
        if (!string.IsNullOrWhiteSpace(sort))
            query = query.OrderBy(sort);
        else
            query = query.OrderBy(e => e.Id);

        var estados = await query
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return estados.Select(e => EstadoResponseDTO.FromEntity(e)).ToList();
    }

    public async Task<long> Count() => await _context.Estados.LongCountAsync();

    public async Task<long> Count(string nome) =>
        await _context.Estados.LongCountAsync(e => e.Nome.ToLower().Contains(nome.ToLower()));
}