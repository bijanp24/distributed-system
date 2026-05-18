using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { service = "core-api", status = "ok" }));

app.MapGet("/db-health", async () =>
{
    var cs = app.Configuration.GetConnectionString("Postgres");
    if (string.IsNullOrEmpty(cs)) return Results.Problem("no connection string");
    try
    {
        await using var conn = new NpgsqlConnection(cs);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT 1", conn);
        var result = await cmd.ExecuteScalarAsync();
        return Results.Ok(new { db = "ok", value = result });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.Run();
