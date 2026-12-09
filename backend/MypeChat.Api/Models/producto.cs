using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace MypeChat.Api.Models;

public class Producto
{
    [Key]
    public int IdProducto { get; set; }

    public int IdNegocio { get; set; }

    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = "";

    public decimal Precio { get; set; }

    public int Stock { get; set; }

    public string? Imagen { get; set; }
}

