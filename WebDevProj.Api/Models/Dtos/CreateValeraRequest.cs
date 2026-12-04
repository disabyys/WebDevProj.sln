using System.ComponentModel.DataAnnotations;

namespace WebDevProj.Api.Models.Dtos;

public class CreateValeraRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 100)]
    public int Health { get; set; } = 100;

    [Range(0, 100)]
    public int Alcohol { get; set; } = 0;

    [Range(-10, 10)]
    public int Cheer { get; set; } = 5;

    [Range(0, 100)]
    public int Fatigue { get; set; } = 0;

    [Range(0, int.MaxValue)]
    public int Money { get; set; } = 100;
}