using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace MypeChat.Api.Models;

public class Pedido
{
    [Key]
    public int IdPedido { get; set; }

    public int IdNegocio { get; set; }

    public int IdCliente { get; set; }

    public int? IdCupon { get; set; }

    public DateTime? FechaPedido { get; set; }

    public decimal Total { get; set; }

    public string EstadoPedido { get; set; } = "";

    public string DireccionEntrega { get; set; } = "";

}