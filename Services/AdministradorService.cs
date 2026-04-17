using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class AdministradorService : IAdministradorService
{
    private readonly AppDbContext _context;

    public AdministradorService(AppDbContext context) => _context = context;

    // CREATE
    public async Task<AdministradorResponseDTO> Create(AdministradorDTO dto)
    {
        var novoAdmin = new Administrador
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Perfil = Perfil.ADMIN,
            Cpf = dto.Cpf,
            DataNascimento = dto.DataNascimento
        };

        _context.Administradores.Add(novoAdmin);
        await _context.SaveChangesAsync();
        return AdministradorResponseDTO.FromEntity(novoAdmin);
    }

    // UPDATE
    public async Task<AdministradorResponseDTO> Update(AdministradorDTO dto, long id)
    {
        var admin = await _context.Administradores.FindAsync(id);

        if (admin == null) throw new Exception("Administrador não encontrado");

        admin.Nome = dto.Nome;
        admin.Email = dto.Email;
        admin.Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha);
        admin.Cpf = dto.Cpf;
        admin.DataNascimento = dto.DataNascimento;

        await _context.SaveChangesAsync();
        return AdministradorResponseDTO.FromEntity(admin);
    }

    // DELETE
    public async Task Delete(long id)
    {
        var admin = await _context.Administradores.FindAsync(id);
        if (admin != null)
        {
            _context.Administradores.Remove(admin);
            await _context.SaveChangesAsync();
        }
    }

    // FIND BY ID
    public async Task<AdministradorResponseDTO?> FindById(long id)
    {
        var admin = await _context.Administradores.FindAsync(id);
        return admin != null ? AdministradorResponseDTO.FromEntity(admin) : null;
    }

    // FIND ALL
    public async Task<List<AdministradorResponseDTO>> FindAll(int page, int size)
    {
        var administradores = await _context.Administradores
            .OrderBy(a => a.Id)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return administradores.Select(a => AdministradorResponseDTO.FromEntity(a)).ToList();
    }

    // FIND BY NOME
    public async Task<List<AdministradorResponseDTO>> FindByNome(string nome, int page, int size, string? sort)
    {
        var query = _context.Administradores
            .Where(a => a.Nome.ToLower().Contains(nome.ToLower()));

        if (!string.IsNullOrWhiteSpace(sort))
            query = query.OrderBy(sort);
        else
            query = query.OrderBy(a => a.Id);

        var admins = await query.Skip(page * size).Take(size).ToListAsync();
        return admins.Select(a => AdministradorResponseDTO.FromEntity(a)).ToList();
    }

    // COUNT
    public async Task<long> Count() => await _context.Administradores.LongCountAsync();

    public async Task<long> Count(string nome) =>
        await _context.Administradores.LongCountAsync(a => a.Nome.ToLower().Contains(nome.ToLower()));

    // LOGIN
    public async Task<UsuarioResponseDTO> Login(string email, string senha)
    {
        var admin = await _context.Administradores.FirstOrDefaultAsync(a => a.Email == email);

        if (admin == null || !BCrypt.Net.BCrypt.Verify(senha, admin.Senha))
            throw new Exception("Administrador não encontrado ou senha incorreta");

        return new UsuarioResponseDTO(admin.Id, admin.Nome, admin.Email, admin.Perfil);
    }
}