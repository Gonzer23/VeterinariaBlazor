using System.ComponentModel.DataAnnotations;

namespace VeterinariaBlazor.Models;

public class Gato : Animal
{
    [Required(ErrorMessage = "El pelaje es obligatorio")]
    public string Pelaje { get; set; } = string.Empty;

    public bool EsDomestico { get; set; }
}