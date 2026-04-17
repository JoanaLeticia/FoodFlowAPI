using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("sugestoes_chefe")]
public class SugestaoChefe
{
    [Key]
    public long Id { get; set; }

    [Required]
    public DateOnly Data { get; set; }

    [Column("item_almoco_id")]
    public long? ItemAlmocoId { get; set; }

    [ForeignKey("ItemAlmocoId")]
    public virtual ItemCardapio ItemAlmoco { get; set; }

    [Column("item_jantar_id")]
    public long? ItemJantarId { get; set; }

    [ForeignKey("ItemJantarId")]
    public virtual ItemCardapio ItemJantar { get; set; }

    public bool IsItemSugestao(ItemCardapio item, TipoPeriodo periodo)
    {
        if (item == null) return false;

        if (periodo == TipoPeriodo.ALMOCO)
        {
            return ItemAlmoco != null && ItemAlmoco.Id == item.Id;
        }
        else
        {
            return ItemJantar != null && ItemJantar.Id == item.Id;
        }
    }
}