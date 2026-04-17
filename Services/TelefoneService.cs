using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class TelefoneService : ITelefoneService
{
    private readonly AppDbContext _context;

    public TelefoneService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TelefoneResponseDTO> Create(TelefoneDTO dto)
    {
        // No C#, buscamos o cliente pelo ID fornecido no DTO
        var cliente = await _context.Clientes
            .Include(c => c.Telefones)
            .FirstOrDefaultAsync(c => c.Id == dto.IdCliente);

        if (cliente == null)
            throw new Exception("Cliente não encontrado.");

        var novoTelefone = new Telefone
        {
            CodArea = dto.CodArea,
            Numero = dto.Numero,
            Cliente = cliente,
            IdCliente = cliente.Id
        };

        _context.Telefones.Add(novoTelefone);
        await _context.SaveChangesAsync();

        return TelefoneResponseDTO.FromEntity(novoTelefone);
    }

    public async Task<TelefoneResponseDTO> Update(TelefoneDTO dto, long id)
    {
        var telefone = await _context.Telefones
            .Include(t => t.Cliente)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (telefone == null)
            throw new ArgumentException($"Telefone com ID {id} não encontrado.");

        // Lógica de troca de cliente caso o ID seja diferente
        if (telefone.IdCliente != dto.IdCliente)
        {
            var novoCliente = await _context.Clientes.FindAsync(dto.IdCliente);
            if (novoCliente == null)
                throw new Exception("Novo cliente não encontrado.");

            telefone.Cliente = novoCliente;
            telefone.IdCliente = novoCliente.Id;
        }

        telefone.CodArea = dto.CodArea;
        telefone.Numero = dto.Numero;

        await _context.SaveChangesAsync();
        return TelefoneResponseDTO.FromEntity(telefone);
    }

    public async Task Delete(long id)
    {
        var telefone = await _context.Telefones.FindAsync(id);
        if (telefone == null)
            throw new Exception("Telefone não encontrado");

        _context.Telefones.Remove(telefone);
        await _context.SaveChangesAsync();
    }

    public async Task<TelefoneResponseDTO?> FindById(long id)
    {
        var telefone = await _context.Telefones.FindAsync(id);
        return telefone != null ? TelefoneResponseDTO.FromEntity(telefone) : null;
    }

    public async Task<List<TelefoneResponseDTO>> FindAll(int page, int pageSize, string? sort)
    {
        var query = _context.Telefones.AsQueryable();

        // Ordenação dinâmica
        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(t => t.Id);

        var lista = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return lista.Select(t => TelefoneResponseDTO.FromEntity(t)).ToList();
    }

    public async Task<List<TelefoneResponseDTO>> FindByNumero(string numero, int page, int pageSize, string? sort)
    {
        var query = _context.Telefones
            .Where(t => t.Numero.Contains(numero));

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(t => t.Id);

        var lista = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return lista.Select(t => TelefoneResponseDTO.FromEntity(t)).ToList();
    }

    public async Task<long> Count() => await _context.Telefones.LongCountAsync();

    public async Task<long> Count(string numero) =>
        await _context.Telefones.LongCountAsync(t => t.Numero.Contains(numero));
}