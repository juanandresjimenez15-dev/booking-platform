namespace BookingPlatform.Api.Models;

/*
 * Modelo principal "Service"
 * Representa un servicio que un proveedor ofrece para agendar.
 */
public class Service
{
    // Identificador único del servicio
    public Guid Id { get; set; } = Guid.NewGuid();

    // Nombre del servicio: "Consulta virtual", "Valoración", etc.
    public string Name { get; set; } = string.Empty;

    // Duración en minutos (ej: 30, 45, 60)
    public int DurationMinutes { get; set; }

    // Precio del servicio (ej: 50000)
    public decimal Price { get; set; }

    // Si el servicio está activo o no (para ocultarlo sin borrarlo)
    public bool IsActive { get; set; } = true;

    // Fecha de creación (UTC recomendado en backend)
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
