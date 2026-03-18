using Microsoft.EntityFrameworkCore;

namespace PlaceIO.Server.Models;

[PrimaryKey(nameof(Id))]
public class Pixel
{
    public long Id { get; set; }
    public required double X { get; set; }
    public required double Y { get; set; }
    public required byte R { get; set; }
    public required byte G { get; set; }
    public required byte B { get; set; }
    public User? Owner { get; set; }
    public long? OwnerId { get; set; }
    public required DateTime TimePlaced { get; set; }
}