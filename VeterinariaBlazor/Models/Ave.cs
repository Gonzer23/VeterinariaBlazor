using System.ComponentModel.DataAnnotations;

namespace VeterinariaBlazor.Models;

public class Ave : Animal
{
    [Required(ErrorMessage = "El tipo de pico es obligatorio")]
    public string TipoPico { get; set; } = string.Empty;

    public bool Vuela { get; set; }
}
