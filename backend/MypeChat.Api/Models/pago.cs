using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class Pago
{
    [Key]
    public int IdPago { get; set; }

    public int IdPedido { get; set; }

    public string MetodoPago { get; set; } = "";

    public string EstaddPago { get; set; } = "";

    public string? RefTrabsaccion { get; set; }

    public DateTime? Fecha { get; set; }
}