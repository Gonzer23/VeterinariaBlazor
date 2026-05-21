using System.ComponentModel.DataAnnotations;

namespace VeterinariaBlazor.Models;

public class AnimalFormulario : IValidatableObject
{
    [Required(ErrorMessage = "Debe seleccionar un tipo de animal")]
    public string TipoAnimal { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "La edad debe estar entre 0 y 100 años")]
    public int Edad { get; set; }

    [Range(1, 500, ErrorMessage = "La altura debe estar entre 1 y 500 centímetros")]
    public decimal Altura { get; set; }

    public string Raza { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;

    public string Pelaje { get; set; } = string.Empty;
    public bool EsDomestico { get; set; }

    public string TipoPico { get; set; } = string.Empty;
    public bool Vuela { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TipoAnimal == "Perro")
        {
            if (string.IsNullOrWhiteSpace(Raza))
            {
                yield return new ValidationResult(
                    "La raza es obligatoria",
                    new[] { nameof(Raza) }
                );
            }

            if (string.IsNullOrWhiteSpace(Tamano))
            {
                yield return new ValidationResult(
                    "El tamaño es obligatorio",
                    new[] { nameof(Tamano) }
                );
            }
        }

        if (TipoAnimal == "Gato")
        {
            if (string.IsNullOrWhiteSpace(Pelaje))
            {
                yield return new ValidationResult(
                    "El pelaje es obligatorio",
                    new[] { nameof(Pelaje) }
                );
            }
        }

        if (TipoAnimal == "Ave")
        {
            if (string.IsNullOrWhiteSpace(TipoPico))
            {
                yield return new ValidationResult(
                    "El tipo de pico es obligatorio",
                    new[] { nameof(TipoPico) }
                );
            }
        }
    }
}