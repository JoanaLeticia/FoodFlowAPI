using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodFlowApi.Services;

public class SugestaoChefService : ISugestaoChefService
{
    private readonly AppDbContext _context;

    public SugestaoChefService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SugestaoChefResponseDTO> Create(SugestaoChefDTO dto)
    {
        if (await _context.SugestoesChefe.AnyAsync(s => s.Data == dto.Data))
        {
            throw new Exception($"Já existe uma sugestão para a data {dto.Data}");
        }

        var sugestao = new SugestaoChefe { Data = dto.Data };

        if (dto.IdItemAlmoco.HasValue)
        {
            var itemAlmoco = await _context.ItensCardapio.FindAsync(dto.IdItemAlmoco.Value);
            if (itemAlmoco == null) throw new Exception("Item de almoço não encontrado.");

            if (Enum.Parse<TipoPeriodo>(itemAlmoco.Periodo) != TipoPeriodo.ALMOCO)
                throw new Exception("O item selecionado não é do período de almoço.");

            sugestao.ItemAlmoco = itemAlmoco;
        }

        if (dto.IdItemJantar.HasValue)
        {
            var itemJantar = await _context.ItensCardapio.FindAsync(dto.IdItemJantar.Value);
            if (itemJantar == null) throw new Exception("Item de jantar não encontrado.");

            if (Enum.Parse<TipoPeriodo>(itemJantar.Periodo) != TipoPeriodo.JANTAR)
                throw new Exception("O item selecionado não é do período de jantar.");

            sugestao.ItemJantar = itemJantar;
        }

        if (sugestao.ItemAlmoco == null && sugestao.ItemJantar == null)
            throw new Exception("Pelo menos um item (almoço ou jantar) deve ser informado.");

        _context.SugestoesChefe.Add(sugestao);
        await _context.SaveChangesAsync();

        return SugestaoChefResponseDTO.FromEntity(sugestao)!;
    }

    public async Task<SugestaoChefResponseDTO> Update(SugestaoChefDTO dto, long id)
    {
        var sugestao = await _context.SugestoesChefe
            .Include(s => s.ItemAlmoco)
            .Include(s => s.ItemJantar)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sugestao == null) throw new Exception("Sugestão não encontrada.");

        if (sugestao.Data != dto.Data)
        {
            if (await _context.SugestoesChefe.AnyAsync(s => s.Data == dto.Data))
                throw new Exception($"Já existe uma sugestão para a data {dto.Data}");
            sugestao.Data = dto.Data;
        }

        if (dto.IdItemAlmoco.HasValue)
        {
            var item = await _context.ItensCardapio.FindAsync(dto.IdItemAlmoco.Value);
            if (item == null || Enum.Parse<TipoPeriodo>(item.Periodo) != TipoPeriodo.ALMOCO)
                throw new Exception("Item de almoço inválido.");
            sugestao.ItemAlmoco = item;
        }
        else sugestao.ItemAlmoco = null;

        if (dto.IdItemJantar.HasValue)
        {
            var item = await _context.ItensCardapio.FindAsync(dto.IdItemJantar.Value);
            if (item == null || Enum.Parse<TipoPeriodo>(item.Periodo) != TipoPeriodo.JANTAR)
                throw new Exception("Item de jantar inválido.");
            sugestao.ItemJantar = item;
        }
        else sugestao.ItemJantar = null;

        await _context.SaveChangesAsync();
        return SugestaoChefResponseDTO.FromEntity(sugestao)!;
    }

    public async Task Delete(long id)
    {
        var sugestao = await _context.SugestoesChefe.FindAsync(id);
        if (sugestao != null)
        {
            _context.SugestoesChefe.Remove(sugestao);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<SugestaoChefResponseDTO?> FindById(long id)
    {
        var sugestao = await _context.SugestoesChefe
            .Include(s => s.ItemAlmoco)
            .Include(s => s.ItemJantar)
            .FirstOrDefaultAsync(s => s.Id == id);

        return SugestaoChefResponseDTO.FromEntity(sugestao);
    }

    public async Task<SugestaoChefResponseDTO?> FindByData(DateOnly data)
    {
        var sugestao = await _context.SugestoesChefe
            .Include(s => s.ItemAlmoco)
            .Include(s => s.ItemJantar)
            .FirstOrDefaultAsync(s => s.Data == data);

        return SugestaoChefResponseDTO.FromEntity(sugestao);
    }

    public async Task<SugestaoChefResponseDTO?> FindSugestaoAtiva()
    {
        var hoje = DateOnly.FromDateTime(DateTime.Now);
        return await FindByData(hoje);
    }

    public async Task DeletarSugestoesAntigas(int diasAtras)
    {
        var dataLimite = DateOnly.FromDateTime(DateTime.Now).AddDays(-diasAtras);
        var antigas = _context.SugestoesChefe.Where(s => s.Data < dataLimite);

        _context.SugestoesChefe.RemoveRange(antigas);
        await _context.SaveChangesAsync();
    }

    public async Task GerarSugestaoAleatoriaDiaria()
    {
        var hoje = DateOnly.FromDateTime(DateTime.Now);

        if (await _context.SugestoesChefe.AnyAsync(s => s.Data == hoje)) return;

        var itemAlmoco = await _context.ItensCardapio
            .Where(i => i.Periodo == "ALMOCO")
            .OrderBy(r => Guid.NewGuid())
            .FirstOrDefaultAsync();

        var itemJantar = await _context.ItensCardapio
            .Where(i => i.Periodo == "JANTAR")
            .OrderBy(r => Guid.NewGuid())
            .FirstOrDefaultAsync();

        if (itemAlmoco != null || itemJantar != null)
        {
            var novaSugestao = new SugestaoChefe
            {
                Data = hoje,
                ItemAlmocoId = itemAlmoco?.Id,
                ItemJantarId = itemJantar?.Id
            };

            _context.SugestoesChefe.Add(novaSugestao);
            await _context.SaveChangesAsync();
        }
    }
}