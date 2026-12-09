using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class DetallePedido
{
    [Key]
    public int IdDetallePedido { get; set; }

    public int  IdPedido { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal SubTotal { get; set; }

}