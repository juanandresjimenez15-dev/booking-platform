namespace BookingPlatform.Api.Dtos;

/*
 * DTO de entrada para crear un Service.
 * DTO = Data Transfer Object:
 * - Lo que llega desde el cliente (web/móvil).
 * - No debe incluir campos del servidor como Id o CreatedAtUtc.
 */
public record CreateServiceRequest(
    string Name,
    int DurationMinutes,
    decimal Price
);
