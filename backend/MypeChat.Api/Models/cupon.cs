using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class Cupon
{
    [Key]
    public int IdCupon { get; set; }

    public int IdNegocio { get; set; }

    public string Codigo { get; set; } = "";

    public string TipoDescuento { get; set; } = "";

    public decimal ValorDescuento { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFinal { get; set; }

    public int? LimiteUsos { get; set; }

    public bool Estado { get; set; }
}