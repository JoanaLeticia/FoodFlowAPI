using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class ClienteService : IClienteService
{
    private readonly AppDbContext _context;

    public ClienteService(AppDbContext context) => _context = context;

    // CREATE
    public async Task<ClienteResponseDTO> Create(ClienteDTO dto)
    {
        var usuarioResponse = await Registrar(dto);
        var cliente = await _context.Clientes
            .Include(c => c.Telefones)
            .Include(c => c.Enderecos)
            .ThenInclude(e => e.Municipio)
            .ThenInclude(m => m.Estado)
            .FirstAsync(c => c.Id == usuarioResponse.Id);

        return ClienteResponseDTO.FromEntity(cliente);
    }

    // REGISTRAR
    public async Task<UsuarioResponseDTO> Registrar(ClienteDTO dto)
    {
        if (await _context.Clientes.AnyAsync(c => c.Email == dto.Email))
            throw new Exception("Email já cadastrado!");

        var novoCliente = new Cliente
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Perfil = Perfil.CLIENTE
        };

        if (dto.ListaTelefone != null)
        {
            novoCliente.Telefones = dto.ListaTelefone.Select(t => new Telefone
            {
                CodArea = t.CodArea,
                Numero = t.Numero,
                Cliente = novoCliente
            }).ToList();
        }

        if (dto.ListaEndereco != null)
        {
            foreach (var endDto in dto.ListaEndereco)
            {
                var municipio = await _context.Municipios.FindAsync(endDto.IdMunicipio);
                if (municipio == null) throw new Exception("Município não encontrado");

                novoCliente.Enderecos.Add(new Endereco
                {
                    Logradouro = endDto.Logradouro,
                    Numero = endDto.Numero,
                    Bairro = endDto.Bairro,
                    Cep = endDto.Cep,
                    Municipio = municipio,
                    Cliente = novoCliente
                });
            }
        }

        _context.Clientes.Add(novoCliente);
        await _context.SaveChangesAsync();

        return new UsuarioResponseDTO(novoCliente.Id, novoCliente.Nome, novoCliente.Email, novoCliente.Perfil);
    }

    // UPDATE (Full)
    public async Task<ClienteResponseDTO> Update(ClienteDTO dto, long id)
    {
        var cliente = await _context.Clientes
            .Include(c => c.Telefones)
            .Include(c => c.Enderecos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente == null) throw new Exception("Cliente não encontrado");

        cliente.Nome = dto.Nome;
        cliente.Email = dto.Email;
        cliente.Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha);

        // Atualização de listas (Simplificada: Remove e adiciona)
        cliente.Telefones.Clear();
        cliente.Enderecos.Clear();

        if (dto.ListaTelefone != null)
            cliente.Telefones = dto.ListaTelefone.Select(t => new Telefone { CodArea = t.CodArea, Numero = t.Numero, Cliente = cliente }).ToList();

        await _context.SaveChangesAsync();
        return ClienteResponseDTO.FromEntity(cliente);
    }

    // UPDATE PARTIAL
    public async Task UpdatePartial(ClienteUpdateDTO dto, long id)
    {
        var cliente = await _context.Clientes.Include(c => c.Telefones).FirstOrDefaultAsync(c => c.Id == id);
        if (cliente == null) throw new Exception("Cliente não encontrado");

        if (dto.Nome != null) cliente.Nome = dto.Nome;

        if (dto.ListaTelefone != null)
        {
            cliente.Telefones.Clear();
            foreach (var telDto in dto.ListaTelefone)
            {
                cliente.Telefones.Add(new Telefone { CodArea = telDto.CodArea, Numero = telDto.Numero, Cliente = cliente });
            }
        }

        await _context.SaveChangesAsync();
    }

    // DELETE
    public async Task Delete(long id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
    }

    // FIND BY ID
    public async Task<ClienteResponseDTO?> FindById(long id)
    {
        var cliente = await _context.Clientes
            .Include(c => c.Telefones)
            .Include(c => c.Enderecos)
            .ThenInclude(e => e.Municipio)
            .FirstOrDefaultAsync(c => c.Id == id);

        return ClienteResponseDTO.FromEntity(cliente);
    }

    // FIND ALL (Paginação)
    public async Task<List<ClienteResponseDTO>> FindAll(int page, int size)
    {
        var clientes = await _context.Clientes
            .OrderBy(c => c.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return clientes.Select(c => ClienteResponseDTO.FromEntity(c)).ToList();
    }

    // FIND BY NOME
    public async Task<List<ClienteResponseDTO>> FindByNome(string nome, int page, int size, string? sort)
    {
        var query = _context.Clientes.Where(c => c.Nome.ToLower().Contains(nome.ToLower()));

        if (!string.IsNullOrWhiteSpace(sort))
            query = query.OrderBy(sort);
        else
            query = query.OrderBy(c => c.Id);

        var clientes = await query.Skip(page * size).Take(size).ToListAsync();
        return clientes.Select(c => ClienteResponseDTO.FromEntity(c)).ToList();
    }

    // LOGIN
    public async Task<UsuarioResponseDTO> Login(string email, string senha)
    {
        var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Email == email);
        if (cliente == null || !BCrypt.Net.BCrypt.Verify(senha, cliente.Senha))
            throw new Exception("Credenciais inválidas");

        return new UsuarioResponseDTO(cliente.Id, cliente.Nome, cliente.Email, cliente.Perfil);
    }

    // FIND ENDERECOS BY EMAIL
    public async Task<List<EnderecoResponseDTO>> FindEnderecosByEmail(string email)
    {
        var cliente = await _context.Clientes
            .Include(c => c.Enderecos)
            .ThenInclude(e => e.Municipio)
            .ThenInclude(m => m.Estado)
            .FirstOrDefaultAsync(c => c.Email == email);

        if (cliente == null) throw new Exception("Cliente não encontrado");

        return cliente.Enderecos.Select(e => EnderecoResponseDTO.FromEntity(e)).ToList();
    }

    public async Task<ClienteResponseDTO?> FindByEmail(string email) =>
        ClienteResponseDTO.FromEntity(await _context.Clientes.FirstOrDefaultAsync(c => c.Email == email));

    public async Task<long> Count() => await _context.Clientes.LongCountAsync();

    public async Task<long> Count(string nome) =>
        await _context.Clientes.CountAsync(c => c.Nome.ToLower().Contains(nome.ToLower()));
}