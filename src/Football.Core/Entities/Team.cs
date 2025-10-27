namespace Football.Core.Entities;

public class Team
{
    public string Name { get; set; } = string.Empty;
    public int Goals { get; set; }
    public List<Player> Players { get; set; } = new();
}