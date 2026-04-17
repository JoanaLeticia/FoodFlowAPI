using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("itens_cardapio")]
public class ItemCardapio
{
    [Key]
    public long Id { get; set; }

    [Required]
    public string Nome { get; set; }

    [MaxLength(500)]
    public string Descricao { get; set; }

    [Required]
    [Column("preco_base")]
    public decimal PrecoBase { get; set; }

    public string Periodo { get; set; }
    [Column("nome_imagem")]
    public string NomeImagem { get; set; }

    public decimal CalcularPrecoComDesconto() => PrecoBase * 0.80m;
}