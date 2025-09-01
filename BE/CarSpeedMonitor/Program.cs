using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
var app = builder.Build();


app.UseCors();

app.MapControllers();

var random = new Random();
var carSpeeds = new Dictionary<string, int>
{
    { "CarA", 0 },
    { "CarB", 0 }
};

//  API per ottenere driver random
app.MapGet("/api/driver/random", () =>
{
    string[] firstNames = { "Mario", "Luigi", "Anna", "Sofia", "Marco" };
    string[] lastNames = { "Rossi", "Bianchi", "Verdi", "Neri", "Gialli" };
    return new
    {
        FirstName = firstNames[random.Next(firstNames.Length)],
        LastName = lastNames[random.Next(lastNames.Length)],
        Age = random.Next(18, 65)
    };
});

//  Endpoint WebSocket
app.Map("/ws", async (HttpContext context) =>
{
    if (context.WebSockets.IsWebSocketRequest)
    {
        using var ws = await context.WebSockets.AcceptWebSocketAsync();
        while (ws.State == WebSocketState.Open)
        {
            carSpeeds["CarA"] = random.Next(50, 160);
            carSpeeds["CarB"] = random.Next(50, 160);

            var json = JsonSerializer.Serialize(carSpeeds);
            var buffer = Encoding.UTF8.GetBytes(json);

            await ws.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);
            await Task.Delay(1000);
        }
    }
    else
    {
        context.Response.StatusCode = 400;
    }
});

//  Abilita i WebSocket
app.UseWebSockets();

app.Run();
