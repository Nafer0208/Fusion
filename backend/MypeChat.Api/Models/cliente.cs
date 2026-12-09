using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class Cliente
{
    [Key]
    public int IdCliente { get; set; }

    public int IdNegocio { get; set; }

    public string Nombre { get; set; } = "";

    public string? Telefono { get; set; }
}