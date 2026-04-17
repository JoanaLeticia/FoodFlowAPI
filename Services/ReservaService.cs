using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodFlowApi.Services;

public class ReservaService : IReservaService
{
    private readonly AppDbContext _context;
    private static readonly TimeOnly HorarioInicioAlmoco = new(11, 30);
    private static readonly TimeOnly HorarioFimAlmoco = new(14, 30);

    public ReservaService(AppDbContext context) => _context = context;

    public async Task<ReservaResponseDTO> Create(ReservaDTO dto, long usuarioId)
    {
        var usuario = await _context.Usuarios.FindAsync(usuarioId)
            ?? throw new Exception("Usuário não encontrado.");

        ValidarHorarioReserva(dto.DataHora);

        var mesa = await _context.Mesas.FindAsync(dto.IdMesa)
            ?? throw new Exception("Mesa não encontrada.");

        if (dto.NumeroPessoas > mesa.Capacidade)
            throw new Exception($"A mesa comporta no máximo {mesa.Capacidade} pessoas.");

        if (await VerificarConflito(mesa.Id, dto.DataHora))
            throw new Exception("A mesa já está reservada neste horário.");

        var reserva = new Reserva
        {
            UsuarioId = usuario.Id,
            MesaId = mesa.Id,
            DataHora = dto.DataHora,
            NumeroPessoas = dto.NumeroPessoas,
            CodigoConfirmacao = GerarCodigoConfirmacao()
        };

        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();

        await _context.Entry(reserva)
            .Reference(r => r.Mesa)
            .LoadAsync();

        await _context.Entry(reserva)
            .Reference(r => r.Usuario)
            .LoadAsync();

        if (reserva.Usuario is Cliente cliente)
        {
            await _context.Entry(cliente)
                .Collection(c => c.Telefones)
                .LoadAsync();
        }

        return ReservaResponseDTO.FromEntity(reserva)!;
    }

    public async Task<ReservaResponseDTO> Update(ReservaDTO dto, long id)
    {
        var reserva = await _context.Reservas
            .Include(r => r.Mesa)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reserva == null)
            throw new Exception($"Reserva com ID {id} não encontrada.");

        ValidarHorarioReserva(dto.DataHora);

        var mesa = await _context.Mesas.FindAsync(dto.IdMesa)
            ?? throw new Exception("Mesa não encontrada.");

        if (dto.NumeroPessoas > mesa.Capacidade)
            throw new Exception($"A mesa comporta no máximo {mesa.Capacidade} pessoas.");

        if (reserva.MesaId != mesa.Id || reserva.DataHora != dto.DataHora)
        {
            if (await VerificarConflito(mesa.Id, dto.DataHora))
                throw new Exception("A mesa já está reservada neste horário.");
        }

        reserva.MesaId = mesa.Id;
        reserva.DataHora = dto.DataHora;
        reserva.NumeroPessoas = dto.NumeroPessoas;

        await _context.SaveChangesAsync();

        return ReservaResponseDTO.FromEntity(reserva)!;
    }

    public async Task<ReservaResponseDTO> CreateConvidado(ReservaConvidadoDTO dto)
    {
        var mesa = await _context.Mesas.FindAsync(dto.IdMesa)
            ?? throw new Exception("Mesa não encontrada.");

        var reserva = new Reserva
        {
            DataHora = dto.DataHora,
            MesaId = mesa.Id,
            NumeroPessoas = dto.NumeroPessoas,
            NomeConvidado = dto.NomeConvidado,
            EmailConvidado = dto.EmailConvidado,
            TelefoneConvidado = dto.TelefoneConvidado,
            CodigoConfirmacao = GerarCodigoConfirmacao()
        };

        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();
        return ReservaResponseDTO.FromEntity(reserva)!;
    }

    public async Task<List<DisponibilidadeMesaResponse>> VerificarDisponibilidade(DateOnly data, int numeroPessoas)
    {
        var mesasCapazes = await _context.Mesas
            .Where(m => m.Capacidade >= numeroPessoas)
            .ToListAsync();

        var resposta = new List<DisponibilidadeMesaResponse>();

        foreach (var mesa in mesasCapazes)
        {
            var horarios = await GerarHorariosDisponiveis(data, mesa);
            if (horarios.Any())
                resposta.Add(new DisponibilidadeMesaResponse(MesaResponseDTO.FromEntity(mesa)!, horarios));
        }

        return resposta;
    }

    private async Task<bool> VerificarConflito(long mesaId, DateTime dataHora)
    {
        var inicioIntervalo = dataHora.AddHours(-1.5);
        var fimIntervalo = dataHora.AddHours(1.5);

        return await _context.Reservas.AnyAsync(r =>
            r.MesaId == mesaId &&
            r.DataHora > inicioIntervalo &&
            r.DataHora < fimIntervalo);
    }

    private async Task<List<string>> GerarHorariosDisponiveis(DateOnly data, Mesa mesa)
    {
        var disponiveis = new List<string>();
        var horarioAtual = HorarioInicioAlmoco;

        while (horarioAtual <= HorarioFimAlmoco)
        {
            var dataHora = data.ToDateTime(horarioAtual);

            if (dataHora >= DateTime.Now.AddHours(24) && !await VerificarConflito(mesa.Id, dataHora))
            {
                disponiveis.Add(horarioAtual.ToString("HH:mm"));
            }

            horarioAtual = horarioAtual.AddMinutes(15);
        }
        return disponiveis;
    }

    public async Task Delete(long id, string login)
    {
        var reserva = await _context.Reservas.Include(r => r.Usuario).FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new Exception("Reserva não encontrada.");

        var usuarioLogado = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == login)
            ?? throw new Exception("Usuário não encontrado.");

        if (reserva.UsuarioId != usuarioLogado.Id && usuarioLogado.Perfil != Perfil.ADMIN)
            throw new UnauthorizedAccessException("Sem permissão para cancelar esta reserva.");

        _context.Reservas.Remove(reserva);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ReservaResponseDTO>> FindByClienteEmail(string email)
    {
        var reservas = await _context.Reservas
            .Include(r => r.Mesa)
            .Include(r => r.Usuario)
            .Where(r => r.Usuario.Email == email || r.EmailConvidado == email)
            .OrderByDescending(r => r.DataHora)
            .ToListAsync();

        return reservas.Select(r => ReservaResponseDTO.FromEntity(r)!).ToList();
    }

    private void ValidarHorarioReserva(DateTime dt)
    {
        var time = TimeOnly.FromDateTime(dt);
        if (time < HorarioInicioAlmoco || time > HorarioFimAlmoco)
            throw new Exception($"Reservas permitidas apenas entre {HorarioInicioAlmoco} e {HorarioFimAlmoco}");
    }

    private void ValidarAntecedenciaMinima(DateTime dataReserva)
    {
        if (dataReserva < DateTime.Now.AddHours(24))
        {
            throw new Exception("As reservas devem ser feitas com no mínimo 24 horas de antecedência.");
        }
    }

    private string GerarCodigoConfirmacao() => Guid.NewGuid().ToString()[..8].ToUpper();

    public async Task Delete(long id)
    {
        var r = await _context.Reservas.FindAsync(id);
        if (r != null) { _context.Reservas.Remove(r); await _context.SaveChangesAsync(); }
    }

    public async Task<ReservaResponseDTO?> FindById(long id) =>
        ReservaResponseDTO.FromEntity(await _context.Reservas.Include(r => r.Mesa).Include(r => r.Usuario).FirstOrDefaultAsync(r => r.Id == id));

    public async Task<ReservaResponseDTO?> FindByCodigoConfirmacao(string codigo) =>
        ReservaResponseDTO.FromEntity(await _context.Reservas.Include(r => r.Mesa).FirstOrDefaultAsync(r => r.CodigoConfirmacao == codigo));

    public async Task<List<ReservaResponseDTO>> FindByUsuarioId(long usuarioId, int page, int pageSize) =>
        await _context.Reservas
        .Include(r => r.Mesa)
        .Include(r => r.Usuario)
        .Where(r => r.UsuarioId == usuarioId).Skip(page * pageSize).Take(pageSize)
            .Select(r => ReservaResponseDTO.FromEntity(r)!).ToListAsync();

    public async Task<List<ReservaResponseDTO>> FindReservasFuturas(long usuarioId) =>
    await _context.Reservas
        .Include(r => r.Mesa)
        .Include(r => r.Usuario)
        .Where(r => r.UsuarioId == usuarioId && r.DataHora >= DateTime.Now)
        .Select(r => ReservaResponseDTO.FromEntity(r)!).ToListAsync();

    public async Task<long> CountByUsuarioId(long usuarioId) => await _context.Reservas.CountAsync(r => r.UsuarioId == usuarioId);

    public async Task<Mesa?> EncontrarMesaDisponivel(DateTime dataHora, int numeroPessoas)
    {
        var mesasCapazes = await _context.Mesas
            .Where(m => m.Capacidade >= numeroPessoas)
            .ToListAsync();

        foreach (var mesa in mesasCapazes)
        {
            if (!await VerificarConflito(mesa.Id, dataHora))
            {
                return mesa;
            }
        }

        return null;
    }
}