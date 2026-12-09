using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    public int IdNegocio { get; set; }

    public string Nombre { get; set; } = "";

    public string Correo { get; set; } = "";

    public string Contraseña { get; set; } = "";
}