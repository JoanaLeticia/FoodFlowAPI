namespace FoodFlowApi.DTOs;

public class PaginacaoResponse<T>
{
    public List<T> Dados { get; set; }
    public int PaginaAtual { get; set; }
    public int TamanhoPagina { get; set; }
    public long TotalRegistros { get; set; }
    public int TotalPaginas { get; set; }

    public PaginacaoResponse(IEnumerable<T> data, int paginaAtual, int tamanhoPagina, long totalRegistros)
    {
        Dados = data.ToList();
        PaginaAtual = paginaAtual;
        TamanhoPagina = tamanhoPagina;
        TotalRegistros = totalRegistros;
        
        // Calcula o total de páginas
        TotalPaginas = tamanhoPagina > 0
            ? (int)Math.Ceiling(totalRegistros / (double)tamanhoPagina)
            : 0;
    }
}