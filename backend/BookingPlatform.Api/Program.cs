using BookingPlatform.Api.Dtos;
using BookingPlatform.Api.Models;

var builder = WebApplication.CreateBuilder(args);

/*
 * ============================
 *  Servicios (Dependency Injection)
 * ============================
 * Aquí registramos "servicios" que la aplicación puede usar.
 * Swagger:
 * - AddEndpointsApiExplorer: permite que Minimal APIs se expongan a Swagger.
 * - AddSwaggerGen: genera documentación OpenAPI (Swagger).
 */
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

/*
 * ============================
 *  Middleware / Pipeline
 * ============================
 * Un "middleware" es una pieza que se ejecuta en cada request.
 * En Development habilitamos Swagger para probar la API fácil.
 */
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/*
 * Si estás trabajando sólo en HTTP local, puedes comentar esto para evitar warnings.
 * En un entorno real (producción) normalmente usas HTTPS.
 */
// app.UseHttpsRedirection();

/*
 * ============================
 *  Almacenamiento temporal (in-memory)
 * ============================
 * Por ahora usamos una lista en memoria para aprender:
 * - cómo recibir datos (DTO)
 * - cómo validar
 * - cómo responder HTTP (200, 201, 400)
 *
 * OJO: Esto se borra si reinicias el servidor.
 * Luego lo cambiaremos por PostgreSQL + EF Core.
 */
var services = new List<Service>();

/*
 * ============================
 *  Health Check
 * ============================
 * Endpoint para verificar que el servicio está vivo.
 * Útil para monitoreo, despliegues, load balancers, etc.
 */
app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "BookingPlatform.Api",
    timeUtc = DateTime.UtcNow
}))
.WithName("Health")
.WithOpenApi();

/*
 * ============================
 *  Services API
 * ============================
 * Representa los servicios que un proveedor ofrece:
 * Ej: "Consulta virtual", "Consulta presencial", etc.
 */

/*
 * GET /api/services
 * Devuelve la lista de servicios actuales.
 */
app.MapGet("/api/services", () =>
{
    return Results.Ok(services);
})
.WithName("ListServices")
.WithOpenApi();

/*
 * POST /api/services
 * Crea un servicio nuevo. Recibe un DTO (CreateServiceRequest).
 * Validamos reglas mínimas y respondemos:
 * - 400 BadRequest si algo está mal
 * - 201 Created si se creó correctamente
 */
app.MapPost("/api/services", (CreateServiceRequest req) =>
{
    // Validación mínima del request
    if (string.IsNullOrWhiteSpace(req.Name))
        return Results.BadRequest(new { error = "Name is required" });

    if (req.DurationMinutes <= 0)
        return Results.BadRequest(new { error = "DurationMinutes must be > 0" });

    if (req.Price < 0)
        return Results.BadRequest(new { error = "Price must be >= 0" });

    // Construimos el modelo (entidad) que se guardará
    var service = new Service
    {
        Name = req.Name.Trim(),
        DurationMinutes = req.DurationMinutes,
        Price = req.Price
    };

    // Guardamos en memoria
    services.Add(service);

    // 201 Created + ubicación del recurso creado
    return Results.Created($"/api/services/{service.Id}", service);
})
.WithName("CreateService")
.WithOpenApi();

app.Run();
