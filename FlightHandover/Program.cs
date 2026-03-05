using FlightHandover.Models;
using FlightHandover.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<FlightService>();
builder.Services.AddSingleton<AlertService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll");
app.UseStaticFiles();

// fixed: route now matches frontend (plural)
app.MapGet("/api/flights", async (FlightService flightService) =>
{
    try
    {
        var flights = await flightService.GetFlightsAsync();
        return Results.Ok(flights);
    }
    catch
    {
        return Results.StatusCode(500);
    }
});

app.MapGet("/api/flights/search", async (string? origin, FlightService flightService) =>
{
    try
    {
        var flights = await flightService.SearchByOriginAsync(origin);
        return Results.Ok(flights);
    }
    catch
    {
        return Results.StatusCode(500);
    }
});

app.MapGet("/api/alerts", (AlertService alertService) =>
{
    return Results.Ok(alertService.GetAlerts());
});

app.MapPost("/api/alerts/dismiss/{id}", (int id, AlertService alertService) =>
{
    alertService.DismissAlert(id);
    return Results.Ok();
});

app.MapGet("/", () => Results.Redirect("/index.html"));

app.Run();
