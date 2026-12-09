using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class Mensaje
{
    [Key]
    public int IdMensaje { get; set; }

    public int IdConversacion { get; set; }

    public string Contenido { get; set; } = "";

    public string TipoMensaje { get; set; } = "";

    public DateTime? FechaHora { get; set; }

    public string? Plataforma { get; set; }


}