using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class SolicitarAsesor
{
    [Key]
    public int IdSolicitarAsesor { get; set; }

    public int IdNegocio { get; set; }

    public int IdCliente { get; set; }

    public string Motivo { get; set; } = "";

    public string Estado { get; set; } = "";

    public DateTime? FechaSolicitud { get; set; }
}