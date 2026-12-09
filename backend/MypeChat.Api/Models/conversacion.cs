using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class Conversacion
{
    [Key]
    public int IdConversacion { get; set; }
    public int IdNegocio { get; set; }
    public int IdCliente { get; set; }
    public DateTime? FechaInicio { get; set; }
    public string Estado { get; set; } = "";

}