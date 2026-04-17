using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("administrador")]
public class Administrador : Usuario
{
    [MaxLength(16)]
    public string Cpf { get; set; }

    [Column("data_nascimento")]
    public DateTime? DataNascimento { get; set; }
}