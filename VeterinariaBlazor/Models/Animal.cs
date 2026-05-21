using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace VeterinariaBlazor.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$tipo")]
[JsonDerivedType(typeof(Perro), "Perro")]
[JsonDerivedType(typeof(Gato), "Gato")]
[JsonDerivedType(typeof(Ave), "Ave")]
public abstract class Animal
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especie es obligatoria")]
    public string Especie { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "La edad debe estar entre 0 y 100 años")]
    public int Edad { get; set; }

    [Range(1, 500, ErrorMessage = "La altura debe estar entre 1 y 500 centímetros")]
    public decimal Altura { get; set; }
}