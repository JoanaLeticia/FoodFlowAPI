using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodFlowApi.Models;

[Table("reservas")]
public class Reserva {
    [Key]
    public long Id { get; set; }

    public long? UsuarioId { get; set; }
    [ForeignKey("UsuarioId")]
    public virtual Usuario Usuario { get; set; }

    public long MesaId { get; set; }
    [ForeignKey("MesaId")]
    public virtual Mesa Mesa { get; set; }

    [Column("data_hora")]
    public DateTime DataHora { get; set; }

    public int? NumeroPessoas { get; set; }
    public string CodigoConfirmacao { get; set; }
    public string NomeConvidado { get; set; }
    public string EmailConvidado { get; set; }
    public string TelefoneConvidado { get; set; }
}