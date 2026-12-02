using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var inventario = new ConcurrentDictionary<Guid, ArticuloInventario>();

app.MapGet("/api/inventarios", () => Results.Ok(inventario.Values.OrderBy(articulo => articulo.Nombre)));

app.MapGet("/api/inventarios/{id:guid}", (Guid id) =>
    inventario.TryGetValue(id, out var articulo)
        ? Results.Ok(articulo)
        : Results.NotFound());

app.MapPost("/api/inventarios", (ArticuloRequest request) =>
{
    if (!EsValido(request))
    {
        return Results.BadRequest(new { mensaje = "El nombre es obligatorio y la cantidad y el precio no pueden ser negativos." });
    }

    var articulo = new ArticuloInventario(Guid.NewGuid(), request.Nombre!.Trim(), request.Cantidad, request.PrecioUnitario);
    inventario[articulo.Id] = articulo;

    return Results.Created($"/api/inventarios/{articulo.Id}", articulo);
});

app.MapPut("/api/inventarios/{id:guid}", (Guid id, ArticuloRequest request) =>
{
    if (!EsValido(request))
    {
        return Results.BadRequest(new { mensaje = "El nombre es obligatorio y la cantidad y el precio no pueden ser negativos." });
    }

    if (!inventario.TryGetValue(id, out var articuloExistente))
    {
        return Results.NotFound();
    }

    var articuloActualizado = new ArticuloInventario(id, request.Nombre!.Trim(), request.Cantidad, request.PrecioUnitario);
    return inventario.TryUpdate(id, articuloActualizado, articuloExistente)
        ? Results.Ok(articuloActualizado)
        : Results.Conflict();
});

app.MapDelete("/api/inventarios/{id:guid}", (Guid id) =>
    inventario.TryRemove(id, out _)
        ? Results.NoContent()
        : Results.NotFound());

app.Run();

static bool EsValido(ArticuloRequest request) =>
    !string.IsNullOrWhiteSpace(request.Nombre) &&
    request.Cantidad >= 0 &&
    request.PrecioUnitario >= 0;

record ArticuloInventario(Guid Id, string Nombre, int Cantidad, decimal PrecioUnitario);
record ArticuloRequest(string? Nombre, int Cantidad, decimal PrecioUnitario);
