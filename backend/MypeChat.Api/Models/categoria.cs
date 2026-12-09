using System.ComponentModel.DataAnnotations;

namespace MypeChat.Api.Models;

public class Categoria
{
    [Key]
    public int IdCategoria { get; set; }

    public int IdNegocio { get; set; }

    public string Nombre { get; set; } = "";
}