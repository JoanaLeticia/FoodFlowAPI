using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class MunicipioService : IMunicipioService
{
    private readonly AppDbContext _context;

    public MunicipioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<MunicipioResponseDTO> Create(MunicipioDTO dto)
    {
        var estado = await _context.Estados.FindAsync(dto.IdEstado);

        if (estado == null)
        {
            throw new ArgumentException($"Estado não encontrado: {dto.IdEstado}");
        }

        var novoMunicipio = new Municipio
        {
            Nome = dto.Nome,
            Estado = estado
        };

        _context.Municipios.Add(novoMunicipio);
        await _context.SaveChangesAsync();

        return MunicipioResponseDTO.FromEntity(novoMunicipio);
    }

    public async Task<MunicipioResponseDTO> Update(MunicipioDTO dto, long id)
    {
        var municipio = await _context.Municipios
            .Include(m => m.Estado)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (municipio == null)
        {
            throw new ArgumentException($"Município com ID {id} não encontrado.");
        }

        var estado = await _context.Estados.FindAsync(dto.IdEstado);
        if (estado == null) throw new ArgumentException("Estado não encontrado.");

        municipio.Nome = dto.Nome;
        municipio.Estado = estado;

        await _context.SaveChangesAsync();
        return MunicipioResponseDTO.FromEntity(municipio);
    }

    public async Task Delete(long id)
    {
        var municipio = await _context.Municipios.FindAsync(id);
        if (municipio != null)
        {
            _context.Municipios.Remove(municipio);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<MunicipioResponseDTO?> FindById(long id)
    {
        var municipio = await _context.Municipios
            .Include(m => m.Estado)
            .FirstOrDefaultAsync(m => m.Id == id);

        return municipio != null ? MunicipioResponseDTO.FromEntity(municipio) : null;
    }

    public async Task<List<MunicipioResponseDTO>> FindAll(int page, int pageSize)
    {
        var municipios = await _context.Municipios
            .Include(m => m.Estado)
            .OrderBy(m => m.Id)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return municipios.Select(m => MunicipioResponseDTO.FromEntity(m)).ToList();
    }

    public async Task<List<MunicipioResponseDTO>> FindByNome(string nome, int page, int pageSize, string? sort)
    {
        var query = _context.Municipios
            .Include(m => m.Estado)
            .Where(m => m.Nome.ToLower().Contains(nome.ToLower()));

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(m => m.Id);

        var municipios = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
        return municipios.Select(m => MunicipioResponseDTO.FromEntity(m)).ToList();
    }

    public async Task<List<MunicipioResponseDTO>> FindByNome(string nome)
    {
        var municipios = await _context.Municipios
            .Include(m => m.Estado)
            .Where(m => m.Nome.ToLower().Contains(nome.ToLower()))
            .ToListAsync();

        return municipios.Select(m => MunicipioResponseDTO.FromEntity(m)).ToList();
    }

    public async Task<List<MunicipioResponseDTO>> FindByEstado(long idEstado, int page, int pageSize, string? sort)
    {
        var query = _context.Municipios
            .Include(m => m.Estado)
            .Where(m => m.EstadoId == idEstado);

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(m => m.Id);

        var municipios = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
        return municipios.Select(m => MunicipioResponseDTO.FromEntity(m)).ToList();
    }

    public async Task<List<MunicipioResponseDTO>> FindByEstado(long idEstado)
    {
        var municipios = await _context.Municipios
            .Include(m => m.Estado)
            .Where(m => m.EstadoId == idEstado)
            .ToListAsync();

        return municipios.Select(m => MunicipioResponseDTO.FromEntity(m)).ToList();
    }

    public async Task<List<Estado>> GetEstados()
    {
        return await _context.Estados.OrderBy(e => e.Nome).ToListAsync();
    }

    public async Task<long> Count() => await _context.Municipios.LongCountAsync();

    public async Task<long> Count(string nome) =>
        await _context.Municipios.CountAsync(m => m.Nome.ToLower().Contains(nome.ToLower()));
}