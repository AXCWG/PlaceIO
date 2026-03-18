using AXExpansion.AXHelper.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlaceIO.Server;
using PlaceIO.Server.Models;

const string origin = "default"; 

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(o => o.AddPolicy(origin, policy => policy.WithOrigins("http://localhost:3000")));
builder.Services.AddSwaggerGen();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddResponseCompression();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var pixel = app.MapGroup("/api/pixel");
pixel.MapGet("/get", (AppDbContext db, double x, double y) =>
        {
            return db.Pixels.OrderBy(o => o.TimePlaced)
                .Select(i => new PixelGetBody(i.X, i.Y, i.R, i.G, i.B, i.Owner == null ? null : i.Owner.Username))
                .LastOrDefault(i => i.X.Equals(x) && i.Y.Equals(y)); 
        }
    )
    .WithName("GetPixel");
pixel.MapGet("/get-group", (AppDbContext db, double x, double y, double dx, double dy) =>
{    

    var d = new Dictionary<(double x, double y), Pixel>();
    var l = db.Pixels
        .Include(o => o.Owner)
        .Where(i => i.X >= x && i.X <= dx && i.Y <= y && i.Y >= dy)
        .OrderBy(o => o.TimePlaced)
        .ToList();
        
     foreach (var pixel1 in l)
     {
         d[(pixel1.X, pixel1.Y)] = pixel1;
     }
     return d.Select(i=>new PixelGetBody(i.Value.X, i.Value.Y, i.Value.R, i.Value.G, i.Value.B, i.Value.Owner?.Username)); 
}); 
pixel.MapPost("/set", (AppDbContext db, [FromForm] SetBody body) =>
{
    db.Pixels.Add(new()
    {
        X = body.X,
        Y = body.Y,
        R = body.R,
        G = body.G,
        B = body.B,
        TimePlaced = DateTime.Now,
        Owner = null, OwnerId = null
    });
    db.SaveChanges();
}).DisableAntiforgery();

using (var s = app.Services.CreateScope())
{
    var db = s.ServiceProvider.GetService<AppDbContext>() ?? throw new NullReferenceException("Failed to get DbContext service. ");
    db.Database.Migrate();
    if (!db.Users.Any(o => o.Username == "Admin"))
    {
        db.Users.Add(new()
        {
            Username = "Admin",
            Password = "Admin".ToSha256String(),
            Created = DateTime.Now,
        });
        db.SaveChanges();
    }
    // #if DEBUG
    // for (int i = -200; i < 200; i++)
    // {
    //     for (int j = -200; j < 200; j++)
    //     {
    //         db.Pixels.Add(new()
    //         {
    //             X = i, Y = j, R = (byte)Random.Shared.Next(256), G = (byte)Random.Shared.Next(256),
    //             B = (byte)Random.Shared.Next(256), TimePlaced =  DateTime.Now,
    //         });
    //     }
    // }
    // db.SaveChanges(); 
    // #endif
}
app.UseCors(origin);
app.UseResponseCompression();
app.Run();

public record PixelGetBody(double X, double Y, byte R, byte G, byte B, string? OwnerName)
{
    public override string ToString()
    {
        return $"{{ X = {X}, Y = {Y}, R = {R}, G = {G}, B = {B}, OwnerName = {OwnerName} }}";
    }
}

class SetBody
{
    public required double X { get; set; }
    public required double Y { get; set; }
    public required byte R { get; set; }
    public required byte G { get; set; }
    public required byte B { get; set; }
}