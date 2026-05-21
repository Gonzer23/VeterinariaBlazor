using System.Text.Json;
using VeterinariaBlazor.Models;

namespace VeterinariaBlazor.Services;

public class AnimalJsonService
{
    private readonly string _rutaArchivo;

    public AnimalJsonService(IWebHostEnvironment environment)
    {
        _rutaArchivo = Path.Combine(environment.ContentRootPath, "Data", "animales.json");
    }

    public async Task<List<Animal>> ObtenerAnimalesAsync()
    {
        if (!File.Exists(_rutaArchivo))
        {
            return new List<Animal>();
        }

        string json = await File.ReadAllTextAsync(_rutaArchivo);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Animal>();
        }

        return JsonSerializer.Deserialize<List<Animal>>(json) ?? new List<Animal>();
    }

    public async Task GuardarAnimalesAsync(List<Animal> animales)
    {
        string carpeta = Path.GetDirectoryName(_rutaArchivo)!;

        if (!Directory.Exists(carpeta))
        {
            Directory.CreateDirectory(carpeta);
        }

        JsonSerializerOptions opciones = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(animales, opciones);

        await File.WriteAllTextAsync(_rutaArchivo, json);
    }
}