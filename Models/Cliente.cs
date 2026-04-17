using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("cliente")]
public class Cliente : Usuario
{
    public virtual ICollection<Telefone> Telefones { get; set; } = new List<Telefone>();
    public virtual ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();
}