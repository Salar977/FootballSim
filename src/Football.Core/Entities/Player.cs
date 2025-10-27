using Football.Core.Enums;

namespace Football.Core.Entities;

public class Player
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int Skill {  get; set; } // 1-100
    public int Stamina { get; set; } // 1-100
    public Position Position { get; set; }

    public void ApplyFatique(int amount)
    {
        Stamina = Math.Max(0, Stamina - amount);
    }
}