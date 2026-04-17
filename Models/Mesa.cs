using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("mesas")]
public class Mesa {
    [Key]
    public long Id { get; set; }
    public int Numero { get; set; }
    public int Capacidade { get; set; }
    public bool Disponivel { get; set; }
    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}