using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class EnderecoService : IEnderecoService
{
    private readonly AppDbContext _context;

    public EnderecoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<EnderecoResponseDTO> Create(EnderecoDTO dto)
    {
        var cliente = await _context.Clientes.FindAsync(dto.IdCliente);
        if (cliente == null) throw new Exception("Cliente não encontrado");

        var municipio = await _context.Municipios.FindAsync(dto.IdMunicipio);
        if (municipio == null) throw new Exception("Município não encontrado");

        var novoEndereco = new Endereco
        {
            Logradouro = dto.Logradouro,
            Numero = dto.Numero,
            Complemento = dto.Complemento,
            Bairro = dto.Bairro,
            Cep = dto.Cep,
            Cliente = cliente,
            Municipio = municipio
        };

        _context.Enderecos.Add(novoEndereco);
        await _context.SaveChangesAsync();

        return EnderecoResponseDTO.FromEntity(novoEndereco);
    }

    public async Task<EnderecoResponseDTO> Update(EnderecoDTO dto, long id)
    {
        var endereco = await _context.Enderecos
            .Include(e => e.Cliente)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (endereco == null) throw new Exception("Endereço não encontrado");

        // Lógica de troca de cliente se o ID for diferente
        if (endereco.IdCliente != dto.IdCliente)
        {
            var novoCliente = await _context.Clientes.FindAsync(dto.IdCliente);
            if (novoCliente == null) throw new Exception("Novo cliente não encontrado");
            endereco.Cliente = novoCliente;
        }

        endereco.Logradouro = dto.Logradouro;
        endereco.Numero = dto.Numero;
        endereco.Complemento = dto.Complemento;
        endereco.Bairro = dto.Bairro;
        endereco.Cep = dto.Cep;

        var municipio = await _context.Municipios.FindAsync(dto.IdMunicipio);
        if (municipio != null) endereco.Municipio = municipio;

        await _context.SaveChangesAsync();
        return EnderecoResponseDTO.FromEntity(endereco);
    }

    public async Task Delete(long id)
    {
        var endereco = await _context.Enderecos.FindAsync(id);
        if (endereco == null) throw new Exception("Endereço não encontrado");

        var temPedidosAtivos = await _context.Pedidos
            .AnyAsync(p => p.AtendimentoId != null &&
                _context.Atendimentos
                    .OfType<AtendimentoDeliveryProprio>()
                    .Any(adp => adp.Id == p.AtendimentoId && adp.EnderecoEntregaId == id) &&
                (p.Status == StatusPedido.PENDENTE || p.Status == StatusPedido.EM_PREPARO));

        if (temPedidosAtivos)
            throw new Exception("Endereço não pode ser excluído pois está vinculado a pedidos ativos");

        _context.Enderecos.Remove(endereco);
        await _context.SaveChangesAsync();
    }

    public async Task<EnderecoResponseDTO?> FindById(long id)
    {
        var endereco = await _context.Enderecos
            .Include(e => e.Municipio)
            .ThenInclude(m => m.Estado)
            .FirstOrDefaultAsync(e => e.Id == id);

        return endereco != null ? EnderecoResponseDTO.FromEntity(endereco) : null;
    }

    public async Task<List<EnderecoResponseDTO>> FindAll(int page, int pageSize, string? sort)
    {
        var query = _context.Enderecos.Include(e => e.Municipio).AsQueryable();

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(e => e.Id);

        var lista = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
        return lista.Select(e => EnderecoResponseDTO.FromEntity(e)).ToList();
    }

    public async Task<List<EnderecoResponseDTO>> FindByLogradouro(string logradouro, int page, int pageSize, string? sort)
    {
        var query = _context.Enderecos
            .Include(e => e.Municipio)
            .Where(e => e.Logradouro.ToLower().Contains(logradouro.ToLower()));

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(e => e.Id);

        var lista = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
        return lista.Select(e => EnderecoResponseDTO.FromEntity(e)).ToList();
    }

    public async Task<List<EnderecoResponseDTO>> FindByMunicipio(long idMunicipio, int page, int pageSize, string? sort)
    {
        var query = _context.Enderecos
            .Include(e => e.Municipio)
            .Where(e => e.MunicipioId == idMunicipio);

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(e => e.Id);

        var lista = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
        return lista.Select(e => EnderecoResponseDTO.FromEntity(e)).ToList();
    }

    public async Task<List<EnderecoResponseDTO>> FindByBairro(string bairro, int page, int pageSize, string? sort)
    {
        var query = _context.Enderecos
            .Include(e => e.Municipio)
            .Where(e => e.Bairro.ToLower().Contains(bairro.ToLower()));

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderBy(e => e.Id);

        var lista = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
        return lista.Select(e => EnderecoResponseDTO.FromEntity(e)).ToList();
    }

    public async Task<List<EnderecoResponseDTO>> FindByClienteId(long clienteId)
    {
        var enderecos = await _context.Enderecos
            .Include(e => e.Municipio)
            .Where(e => e.IdCliente == clienteId)
            .ToListAsync();

        return enderecos.Select(e => EnderecoResponseDTO.FromEntity(e)).ToList();
    }

    public async Task<long> Count() => await _context.Enderecos.LongCountAsync();

    public async Task<long> Count(string logradouro) =>
        await _context.Enderecos.CountAsync(e => e.Logradouro.ToLower().Contains(logradouro.ToLower()));

    public async Task<long> CountByBairro(string bairro) =>
        await _context.Enderecos.CountAsync(e => e.Bairro.ToLower().Contains(bairro.ToLower()));
}