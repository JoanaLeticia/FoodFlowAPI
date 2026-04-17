using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class UsuarioService : IUsuarioService
{
    private readonly AppDbContext _context;

    public UsuarioService(AppDbContext context) => _context = context;

    public async Task<UsuarioResponseDTO?> UpdateNome(string email, string nome)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        if (usuario == null) return null;

        usuario.Nome = nome;
        await _context.SaveChangesAsync();
        return UsuarioResponseDTO.FromEntity(usuario);
    }

    public async Task UpdateSenha(string login, string novaSenha, string senhaAtual)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == login);
        if (usuario == null) throw new Exception("Usuário não encontrado");

        if (!BCrypt.Net.BCrypt.Verify(senhaAtual, usuario.Senha))
            throw new UnauthorizedAccessException("Senha atual incorreta");

        usuario.Senha = BCrypt.Net.BCrypt.HashPassword(novaSenha);
        await _context.SaveChangesAsync();
    }

    public async Task<List<UsuarioResponseDTO>> FindAll(int page, int pageSize, string? sort)
    {
        var query = _context.Usuarios.AsQueryable();

        if (!string.IsNullOrWhiteSpace(sort))
            query = query.OrderBy(sort);
        else
            query = query.OrderBy(u => u.Id);

        var usuarios = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return usuarios.Select(u => UsuarioResponseDTO.FromEntity(u)!).ToList();
    }

    public async Task<long> Count() => await _context.Usuarios.LongCountAsync();

    public async Task<UsuarioResponseDTO?> FindById(long id) =>
        UsuarioResponseDTO.FromEntity(
            await _context.Usuarios.FindAsync(id)
        );

    public async Task<UsuarioResponseDTO?> FindByEmail(string email) =>
        UsuarioResponseDTO.FromEntity(
            await _context.Usuarios.FirstOrDefaultAsync(
                    u => u.Email == email
                )
            );

    public async Task<UsuarioResponseDTO?> FindByEmailAndSenha(string email, string senha)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(senha, usuario.Senha))
        {
            throw new Exception("Email ou senha inválidos");
        }

        return UsuarioResponseDTO.FromEntity(usuario);
    }

    public async Task<List<UsuarioResponseDTO>> FindByNome(string nome, int page, int size, string? sort)
    {
        var query = _context.Usuarios
            .Where(u => u.Nome.ToLower().Contains(nome.ToLower()));

        if (!string.IsNullOrWhiteSpace(sort))
            query = query.OrderBy(sort);
        else
            query = query.OrderBy(u => u.Id);

        var usuarios = await query
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        return usuarios.Select(u => UsuarioResponseDTO.FromEntity(u)!).ToList();
    }

    public async Task<long> Count(string nome)
    {
        return await _context.Usuarios
            .Where(u => u.Nome.ToLower().Contains(nome.ToLower()))
            .LongCountAsync();
    }
}