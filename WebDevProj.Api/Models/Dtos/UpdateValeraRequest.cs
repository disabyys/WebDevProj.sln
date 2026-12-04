using System.ComponentModel.DataAnnotations;

namespace WebDevProj.Api.Models.Dtos;

public class UpdateValeraRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 100)]
    public int Health { get; set; }

    [Range(0, 100)]
    public int Alcohol { get; set; }

    [Range(-10, 10)]
    public int Cheer { get; set; }

    [Range(0, 100)]
    public int Fatigue { get; set; }

    [Range(0, int.MaxValue)]
    public int Money { get; set; }
}