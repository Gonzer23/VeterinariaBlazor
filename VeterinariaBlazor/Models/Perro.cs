using System.ComponentModel.DataAnnotations;

namespace VeterinariaBlazor.Models;

public class Perro : Animal
{
    [Required(ErrorMessage = "La raza es obligatoria")]
    public string Raza { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tamaño es obligatorio")]
    public string Tamano { get; set; } = string.Empty;
}
