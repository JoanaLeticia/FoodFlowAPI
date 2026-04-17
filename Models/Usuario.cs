using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("usuario")]
public class Usuario
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    public string Nome { get; set; }

    [MaxLength(30)]
    [EmailAddress]
    public string Email { get; set; }

    public string? Senha { get; set; }

    public Perfil Perfil { get; set; }
}