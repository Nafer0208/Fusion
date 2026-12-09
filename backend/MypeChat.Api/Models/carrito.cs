using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class Carrito
{
    [Key]
    public int IdCarrito { get; set; }

    public int IdCliente { get; set; }

    public DateTime? FechaDeCreacion { get; set; }

    public DateTime? FechaDeActualizacion { get; set; }
}   