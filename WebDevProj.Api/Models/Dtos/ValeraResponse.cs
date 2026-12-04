namespace WebDevProj.Api.Models.Dtos;

public class ValeraResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Health { get; set; }
    public int Alcohol { get; set; }
    public int Cheer { get; set; }
    public int Fatigue { get; set; }
    public int Money { get; set; }
    public int UserId { get; set; }

    public static ValeraResponse From(Valera v) => new()
    {
        Id = v.Id,
        Name = v.Name,
        Health = v.Health,
        Alcohol = v.Alcohol,
        Cheer = v.Cheer,
        Fatigue = v.Fatigue,
        Money = v.Money,
        UserId = v.UserId
    };
}