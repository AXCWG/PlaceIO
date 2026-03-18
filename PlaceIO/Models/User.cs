using System.ComponentModel.DataAnnotations;
using AXExpansion.AXHelper.Extensions;
using Microsoft.EntityFrameworkCore;

namespace PlaceIO.Models;

[PrimaryKey(nameof(Uid))]
public class User
{
    /// <summary>
    /// 0 for anonymous.
    /// </summary>
    public long Uid { get; set; }
    [MaxLength(255)]
    public required string Username { get; set; }
    
    public required string Password
    {
        get;
        set;
    }

    public string? Email { get; set; }
    public byte[]? Avatar { get; set; }
    public required DateTime Created { get; set; }
    public ICollection<Pixel> PixelsOwned { get; set; } = new List<Pixel>();
}