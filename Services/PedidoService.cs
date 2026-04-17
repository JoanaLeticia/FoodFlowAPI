using FoodFlowApi.Data;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FoodFlowApi.Services;

public class PedidoService : IPedidoService
{
    private readonly AppDbContext _context;

    public PedidoService(AppDbContext context) => _context = context;

    public async Task<PedidoResponseDTO> Create(PedidoDTO dto, string email)
    {
        var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Email == email)
            ?? throw new Exception("Cliente não encontrado.");

        var pedido = new Pedido
        {
            Cliente = cliente,
            Periodo = ((TipoPeriodo)dto.IdPeriodo).ToString(),
            DataPedido = DateTime.Now,
            Status = StatusPedido.PENDENTE,
            Itens = new List<ItemCardapio>()
        };

        if (dto.IdsItens == null || !dto.IdsItens.Any())
            throw new Exception("O pedido deve conter ao menos um item.");

        foreach (var idItem in dto.IdsItens)
        {
            var item = await _context.ItensCardapio.FindAsync(idItem)
                ?? throw new Exception($"Item {idItem} não encontrado.");

            if (item.Periodo != pedido.Periodo)
                throw new Exception($"O item '{item.Nome}' não pertence ao período selecionado.");

            pedido.Itens.Add(item);
        }

        pedido.Atendimento = await CriarAtendimento(dto);

        var hoje = DateOnly.FromDateTime(DateTime.Now);
        var sugestaoAtiva = await _context.SugestoesChefe
            .Include(s => s.ItemAlmoco).Include(s => s.ItemJantar)
            .FirstOrDefaultAsync(s => s.Data == hoje);

        pedido.ValorTotal = CalcularTotal(pedido, sugestaoAtiva);

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        return await RecalcularEConverterParaDTO(pedido);
    }

    private async Task<Atendimento> CriarAtendimento(PedidoDTO dto)
    {
        TipoAtendimento tipo = (TipoAtendimento)dto.IdTipoAtendimento;

        return tipo switch
        {
            TipoAtendimento.PRESENCIAL => new AtendimentoPresencial
            {
                NumeroMesa = dto.NumeroMesa ?? 0
            },

            TipoAtendimento.DELIVERY_PROPRIO => new AtendimentoDeliveryProprio
            {
                EnderecoEntregaId = dto.IdEndereco ?? throw new Exception("Endereço obrigatório"),
                TaxaEntrega = 5.00m
            },

            TipoAtendimento.DELIVERY_APLICATIVO => new AtendimentoDeliveryAplicativo
            {
                EnderecoEntregaId = dto.IdEndereco ?? throw new Exception("Endereço obrigatório"),
                ParceiroId = dto.IdParceiro ?? throw new Exception("Parceiro obrigatório")
            },

            _ => throw new Exception("Tipo de atendimento inválido.")
        };
    }

    public async Task<PedidoResponseDTO> UpdateStatus(long id, StatusPedido novoStatus)
    {
        var pedido = await _context.Pedidos.FindAsync(id)
            ?? throw new Exception("Pedido não encontrado.");

        ValidarTransicaoStatus(pedido.Status, novoStatus);

        pedido.Status = novoStatus;
        await _context.SaveChangesAsync();
        return await RecalcularEConverterParaDTO(pedido);
    }

    private decimal CalcularTotal(Pedido p, SugestaoChefe? s)
    {
        decimal subtotal = 0;
        foreach (var item in p.Itens)
        {
            bool isSugestao = s != null && s.IsItemSugestao(item, Enum.Parse<TipoPeriodo>(p.Periodo));
            subtotal += isSugestao ? item.CalcularPrecoComDesconto() : item.PrecoBase;
        }
        return subtotal + (p.Atendimento?.CalcularTaxa() ?? 0);
    }

    private async Task<PedidoResponseDTO> RecalcularEConverterParaDTO(Pedido pedido)
    {
        var pedidoCompleto = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Itens)
            .Include(p => p.Atendimento)
            .FirstOrDefaultAsync(p => p.Id == pedido.Id);

        if (pedidoCompleto?.Atendimento is AtendimentoDeliveryProprio proprio)
        {
            await _context.Entry(proprio).Reference(a => a.EnderecoEntrega)
                .Query()
                .Include(e => e.Municipio)
                    .ThenInclude(m => m.Estado)
                .LoadAsync();
        }
        else if (pedidoCompleto?.Atendimento is AtendimentoDeliveryAplicativo app)
        {
            await _context.Entry(app).Reference(a => a.EnderecoEntrega)
                .Query()
                .Include(e => e.Municipio)
                    .ThenInclude(m => m.Estado)
                .LoadAsync();

            await _context.Entry(app).Reference(a => a.Parceiro).LoadAsync();
        }

        var dataOnly = DateOnly.FromDateTime(pedido.DataPedido);
        var sugestao = await _context.SugestoesChefe.FirstOrDefaultAsync(s => s.Data == dataOnly);

        return PedidoResponseDTO.FromEntity(pedidoCompleto, sugestao)!;
    }

    public async Task<List<PedidoResponseDTO>> FindAll(int page, int pageSize, string? sort)
    {
        var query = _context.Pedidos.AsQueryable();
        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderByDescending(p => p.DataPedido);

        var pedidos = await query.Skip(page * pageSize).Take(pageSize).ToListAsync();
        var listaDTO = new List<PedidoResponseDTO>();
        foreach (var p in pedidos) listaDTO.Add(await RecalcularEConverterParaDTO(p));
        return listaDTO;
    }

    private void ValidarTransicaoStatus(StatusPedido atual, StatusPedido novo)
    {
        if (atual == StatusPedido.CANCELADO || atual == StatusPedido.CONCLUIDO)
            throw new Exception("Não é possível alterar status de pedidos finalizados.");
    }

    public async Task<PedidoResponseDTO?> FindById(long id) => await RecalcularEConverterParaDTO(await _context.Pedidos.FindAsync(id));

    public async Task<long> Count() => await _context.Pedidos.LongCountAsync();

    public async Task Delete(long id)
    {
        var p = await _context.Pedidos.FindAsync(id);
        if (p != null && (p.Status == StatusPedido.PENDENTE || p.Status == StatusPedido.CANCELADO))
        {
            _context.Pedidos.Remove(p);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<PedidoResponseDTO> Update(PedidoDTO dto, long id)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Itens)
            .Include(p => p.Atendimento)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new Exception($"Pedido com ID {id} não encontrado.");

        if (pedido.Status != StatusPedido.PENDENTE)
            throw new Exception("Apenas pedidos pendentes podem ser editados.");

        pedido.Periodo = ((TipoPeriodo)dto.IdPeriodo).ToString();

        if (dto.IdsItens != null && dto.IdsItens.Any())
        {
            pedido.Itens.Clear();
            foreach (var idItem in dto.IdsItens)
            {
                var item = await _context.ItensCardapio.FindAsync(idItem)
                    ?? throw new Exception($"Item com ID {idItem} não encontrado.");

                if (item.Periodo != pedido.Periodo)
                    throw new Exception($"O item '{item.Nome}' não pertence ao período selecionado.");

                pedido.Itens.Add(item);
            }
        }

        var hoje = DateOnly.FromDateTime(DateTime.Now);
        var sugestaoAtiva = await _context.SugestoesChefe
            .Include(s => s.ItemAlmoco).Include(s => s.ItemJantar)
            .FirstOrDefaultAsync(s => s.Data == hoje);

        pedido.ValorTotal = CalcularTotal(pedido, sugestaoAtiva);

        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();

        return await RecalcularEConverterParaDTO(pedido);
    }

    public async Task<List<PedidoResponseDTO>> FindByClienteId(long clienteId, int page, int pageSize)
    {
        var query = _context.Pedidos
            .Where(p => p.Cliente.Id == clienteId)
            .OrderByDescending(p => p.DataPedido)
            .AsQueryable();

        if (pageSize > 0)
            query = query.Skip(page * pageSize).Take(pageSize);

        var pedidos = await query.ToListAsync();

        var listaDTO = new List<PedidoResponseDTO>();
        foreach (var p in pedidos) listaDTO.Add(await RecalcularEConverterParaDTO(p));
        return listaDTO;
    }

    public async Task<List<PedidoResponseDTO>> PedidosUsuarioLogado(string email)
    {
        var pedidos = await _context.Pedidos
            .Where(p => p.Cliente.Email == email)
            .OrderByDescending(p => p.DataPedido)
            .ToListAsync();

        var listaDTO = new List<PedidoResponseDTO>();
        foreach (var p in pedidos) listaDTO.Add(await RecalcularEConverterParaDTO(p));
        return listaDTO;
    }

    public async Task<List<PedidoResponseDTO>> FindByStatus(StatusPedido status, int page, int size, string? sort)
    {
        var query = _context.Pedidos
            .Where(p => p.Status == status)
            .AsQueryable();

        query = !string.IsNullOrWhiteSpace(sort) ? query.OrderBy(sort) : query.OrderByDescending(p => p.DataPedido);

        if (size > 0)
            query = query.Skip(page * size).Take(size);

        var pedidos = await query.ToListAsync();

        var listaDTO = new List<PedidoResponseDTO>();
        foreach (var p in pedidos) listaDTO.Add(await RecalcularEConverterParaDTO(p));
        return listaDTO;
    }

    public async Task<long> CountByClienteId(long clienteId)
    {
        return await _context.Pedidos.CountAsync(p => p.Cliente.Id == clienteId);
    }

    public async Task<long> CountByStatus(StatusPedido status)
    {
        return await _context.Pedidos.CountAsync(p => p.Status == status);
    }

    public async Task<PedidoResponseDTO?> FindLastByUser(string email)
    {
        var clienteExiste = await _context.Clientes.AnyAsync(c => c.Email == email);
        if (!clienteExiste)
            throw new Exception("Cliente não encontrado.");

        var ultimoPedido = await _context.Pedidos
            .Where(p => p.Cliente.Email == email)
            .OrderByDescending(p => p.DataPedido)
            .FirstOrDefaultAsync()
            ?? throw new Exception("Nenhum pedido encontrado para este usuário.");

        return await RecalcularEConverterParaDTO(ultimoPedido);
    }

    public async Task<List<PedidoResponseDTO>> FindByClienteEmail(string email)
    {
        return await PedidosUsuarioLogado(email);
    }
}