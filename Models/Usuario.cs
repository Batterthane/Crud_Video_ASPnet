using System.ComponentModel.DataAnnotations;

namespace CrudUsuarios.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "Correo no válido")]
    public string Correo { get; set; } = string.Empty;

    [RegularExpression(@"^[0-9\-]*$", ErrorMessage = "El teléfono solo puede llevar números y guiones")]
    [StringLength(20, ErrorMessage = "El teléfono no puede pasar de 20 caracteres")]
    public string? Telefono { get; set; }
}
