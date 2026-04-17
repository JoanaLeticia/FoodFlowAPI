using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("estado")]
public class Estado
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(60)]
    public string Nome { get; set; }

    [Required]
    [MaxLength(2)]
    public string Sigla { get; set; }
}